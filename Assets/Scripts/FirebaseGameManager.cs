
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using UnityEngine;

public class FirebaseGameManager : MonoBehaviour
{
    public static FirebaseGameManager Instance { get; private set; }

    public const int DefaultWaterMl = 50;
    public const int DefaultNectarPts = 100;
    public const string NoTaskSelected = "NONE";

    [Header("Firebase Realtime Database")]
    [SerializeField] private string databaseUrl = "";

    [Header("Screens & Navigation")]
    [SerializeField] private GameObject authPanel;
    [SerializeField] private GameObject mainScreenPanel;
    [SerializeField] private GameObject taskSelectionPanel;
    [SerializeField] private GameObject arCameraContainer;
    [SerializeField] private GameObject rewardScreenObject;

    [Header("Auth UI")]
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text statusText;

    [Header("Main HUD UI")]
    [SerializeField] private TMP_Text waterMlText;
    [SerializeField] private TMP_Text nectarPtsText;
    [SerializeField] private TMP_Text taskStatusText;

    [Header("Player State")]
    [SerializeField] private int waterMl = DefaultWaterMl;
    [SerializeField] private int nectarPts = DefaultNectarPts;
    [SerializeField] private string selectedTask = NoTaskSelected;
    [SerializeField] private bool dailyTaskCompleted = false;

    private FirebaseAuth auth;
    private DatabaseReference dbRoot;
    private bool isFirebaseReady = false;

    public int WaterMl => waterMl;
    public int NectarPts => nectarPts;
    public string SelectedTask => selectedTask;
    public bool DailyTaskCompleted => dailyTaskCompleted;

    public string CurrentUserId =>
        auth != null && auth.CurrentUser != null
            ? auth.CurrentUser.UserId
            : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ShowAuthScreen();
        RefreshStatsUI();
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        SetStatus("Initializing...");

        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.Result != DependencyStatus.Available)
                {
                    Debug.LogError(
                        $"[Firebase] Could not resolve dependencies: {task.Result}"
                    );

                    SetStatus($"Firebase error: {task.Result}");
                    return;
                }

                auth = FirebaseAuth.DefaultInstance;

                if (auth.CurrentUser != null)
                {
                    auth.SignOut();
                }

                FirebaseDatabase dbInstance =
                    string.IsNullOrWhiteSpace(databaseUrl)
                        ? FirebaseDatabase.DefaultInstance
                        : FirebaseDatabase.GetInstance(databaseUrl.Trim());

                dbRoot = dbInstance.RootReference;
                isFirebaseReady = true;

                SetStatus("Please log in or sign up.");
            });
    }

    public void SignUpFromUI()
    {
        if (!TryReadCredentials(out string email, out string password))
            return;

        _ = SignUpAsync(email, password);
    }

    public void LogInFromUI()
    {
        if (!TryReadCredentials(out string email, out string password))
            return;

        _ = LogInAsync(email, password);
    }

    private bool TryReadCredentials(
        out string email,
        out string password)
    {
        email = emailInput != null
            ? emailInput.text.Trim()
            : "";

        password = passwordInput != null
            ? passwordInput.text
            : "";

        if (!isFirebaseReady)
        {
            SetStatus("Initializing...");
            return false;
        }

        if (string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password))
        {
            SetStatus("Please enter email and password.");
            return false;
        }

        return true;
    }

    public async Task SignUpAsync(string email, string password)
    {
        try
        {
            SetStatus("Creating account...");

            AuthResult result =
                await auth.CreateUserWithEmailAndPasswordAsync(
                    email,
                    password
                );

            string uid = result.User.UserId;

            waterMl = DefaultWaterMl;
            nectarPts = DefaultNectarPts;
            selectedTask = NoTaskSelected;
            dailyTaskCompleted = false;

            ShowMainScreen();
            RefreshStatsUI();

            SetStatus($"Signed up as {result.User.Email}");

            await SaveUserData(uid, result.User.Email);
        }
        catch (Exception ex)
        {
            Debug.LogWarning(
                $"[Firebase Auth] Sign up failed: {ex.Message}"
            );

            SetStatus(
                $"Sign up failed: {GetFriendlyAuthMessage(ex)}"
            );
        }
    }

    public async Task LogInAsync(string email, string password)
    {
        try
        {
            SetStatus("Logging in...");

            AuthResult result =
                await auth.SignInWithEmailAndPasswordAsync(
                    email,
                    password
                );

            string uid = result.User.UserId;

            SetStatus($"Logged in as {result.User.Email}");

            await LoadOrCreateUserData(uid, result.User.Email);
        }
        catch (Exception ex)
        {
            Debug.LogWarning(
                $"[Firebase Auth] Log in failed: {ex.Message}"
            );

            SetStatus(
                $"Log in failed: {GetFriendlyAuthMessage(ex)}"
            );
        }
    }

    [ContextMenu("Sign Out Current User")]
    public void SignOut()
    {
        if (auth != null)
        {
            auth.SignOut();
        }

        selectedTask = NoTaskSelected;
        dailyTaskCompleted = false;

        ShowAuthScreen();
        SetStatus("Please log in or sign up.");
    }

    private async Task LoadOrCreateUserData(
        string uid,
        string email)
    {
        if (dbRoot == null || string.IsNullOrEmpty(uid))
            return;

        DataSnapshot snapshot =
            await dbRoot.Child("users").Child(uid).GetValueAsync();

        if (!snapshot.Exists)
        {
            waterMl = DefaultWaterMl;
            nectarPts = DefaultNectarPts;
            selectedTask = NoTaskSelected;
            dailyTaskCompleted = false;

            ShowMainScreen();
            RefreshStatsUI();

            await SaveUserData(uid, email);
            return;
        }

        waterMl =
            snapshot.Child("waterMl").Exists &&
            int.TryParse(
                snapshot.Child("waterMl").Value.ToString(),
                out int loadedWater
            )
                ? loadedWater
                : DefaultWaterMl;

        nectarPts =
            snapshot.Child("nectarPts").Exists &&
            int.TryParse(
                snapshot.Child("nectarPts").Value.ToString(),
                out int loadedNectar
            )
                ? loadedNectar
                : DefaultNectarPts;

        selectedTask =
            snapshot.Child("selectedTask").Exists &&
            snapshot.Child("selectedTask").Value != null
                ? snapshot.Child("selectedTask").Value.ToString()
                : NoTaskSelected;

        dailyTaskCompleted =
            snapshot.Child("dailyTaskCompleted").Exists &&
            bool.TryParse(
                snapshot.Child("dailyTaskCompleted").Value.ToString(),
                out bool loadedDone
            )
                ? loadedDone
                : false;

        ShowMainScreen();
        RefreshStatsUI();

        SetStatus("Loaded user progress.");
    }

    public async Task SaveUserData(
        string uidOverride = null,
        string emailOverride = null)
    {
        string uid = !string.IsNullOrEmpty(uidOverride)
            ? uidOverride
            : CurrentUserId;

        if (dbRoot == null || string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning(
                "[Firebase DB] Cannot save: no authenticated user or DB not ready."
            );

            return;
        }

        string email = !string.IsNullOrEmpty(emailOverride)
            ? emailOverride
            : (auth.CurrentUser != null
                ? auth.CurrentUser.Email
                : "");

        Dictionary<string, object> data =
            new Dictionary<string, object>
            {
                { "email", email },
                { "waterMl", waterMl },
                { "nectarPts", nectarPts },
                { "selectedTask", selectedTask },
                { "dailyTaskCompleted", dailyTaskCompleted },
                { "lastUpdated", DateTime.UtcNow.ToString("o") }
            };

        await dbRoot.Child("users")
            .Child(uid)
            .UpdateChildrenAsync(data);

        Debug.Log(
            $"[Firebase DB] Saved user {uid}: " +
            $"waterMl={waterMl}, nectarPts={nectarPts}, " +
            $"task={selectedTask}, completed={dailyTaskCompleted}"
        );
    }

    public void OpenTaskSelection()
    {
        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        if (arCameraContainer != null)
            arCameraContainer.SetActive(false);

        if (taskSelectionPanel != null)
            taskSelectionPanel.SetActive(true);
    }

    public void CloseTaskSelectionToMainScreen()
    {
        if (taskSelectionPanel != null)
            taskSelectionPanel.SetActive(false);

        if (arCameraContainer != null)
            arCameraContainer.SetActive(false);

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        ShowMainScreen();
        RefreshStatsUI();
    }

    public void SelectTaskAndOpenCamera(string taskName)
    {
        selectedTask = taskName;
        dailyTaskCompleted = false;

        if (mainScreenPanel != null)
            mainScreenPanel.SetActive(false);

        if (taskSelectionPanel != null)
            taskSelectionPanel.SetActive(false);

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        if (arCameraContainer != null)
            arCameraContainer.SetActive(true);

        RefreshStatsUI();
        _ = SaveUserData();
    }

    public void ReturnToMainScreenFromAR()
    {
        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);

        if (arCameraContainer != null)
            arCameraContainer.SetActive(false);

        if (taskSelectionPanel != null)
            taskSelectionPanel.SetActive(false);

        ShowMainScreen();
        RefreshStatsUI();
    }

    // NEW: Spend water when watering the plant.
    public bool SpendWater(int amount)
    {
        if (amount <= 0 || waterMl < amount)
        {
            Debug.Log("Not enough water!");
            return false;
        }

        waterMl -= amount;

        RefreshStatsUI();
        _ = SaveUserData();

        Debug.Log($"Spent {amount} ml of water.");

        return true;
    }

    // NEW: Spend nectar when feeding the plant.
    public bool SpendNectar(int amount)
    {
        if (amount <= 0 || nectarPts < amount)
        {
            Debug.Log("Not enough nectar!");
            return false;
        }

        nectarPts -= amount;

        RefreshStatsUI();
        _ = SaveUserData();

        Debug.Log($"Spent {amount} nectar points.");

        return true;
    }

    public void AddWater(int amount)
    {
        waterMl += amount;

        RefreshStatsUI();
        _ = SaveUserData();
    }

    public void AddNectar(int amount, bool markTaskCompleted = true)
    {
        nectarPts += amount;

        if (markTaskCompleted)
        {
            dailyTaskCompleted = true;
        }

        RefreshStatsUI();
        _ = SaveUserData();
    }

    public void ShowAuthScreen()
    {
        if (authPanel != null)
            authPanel.SetActive(true);

        if (mainScreenPanel != null)
            mainScreenPanel.SetActive(false);

        if (taskSelectionPanel != null)
            taskSelectionPanel.SetActive(false);

        if (arCameraContainer != null)
            arCameraContainer.SetActive(false);

        if (rewardScreenObject != null)
            rewardScreenObject.SetActive(false);
    }

    public void ShowMainScreen()
    {
        if (authPanel != null)
            authPanel.SetActive(false);

        if (mainScreenPanel != null)
            mainScreenPanel.SetActive(true);
    }

    public void RefreshStatsUI()
    {
        if (waterMlText != null)
            waterMlText.text = $"{waterMl} ml";

        if (nectarPtsText != null)
            nectarPtsText.text = $"{nectarPts} pts";

        if (taskStatusText != null)
        {
            if (selectedTask == NoTaskSelected)
            {
                taskStatusText.text = "No task selected";
            }
            else
            {
                taskStatusText.text = dailyTaskCompleted
                    ? $"{selectedTask} (Completed)"
                    : $"Task: {selectedTask}";
            }
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log($"[Firebase] {message}");
    }

    private string GetFriendlyAuthMessage(Exception ex)
    {
        string msg = ex.InnerException != null
            ? ex.InnerException.Message
            : ex.Message;

        if (msg.Contains("INVALID_LOGIN_CREDENTIALS") ||
            msg.Contains("password"))
        {
            return "Invalid email or password.";
        }

        if (msg.Contains("EMAIL_EXISTS"))
        {
            return "That email is already registered.";
        }

        if (msg.Contains("WEAK_PASSWORD"))
        {
            return "Password should be at least 6 characters.";
        }

        return msg;
    }
}

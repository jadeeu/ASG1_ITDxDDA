# [GrowWithMe] - DDA README

## Project Overview

[ProjectName] is an augmented reality habit and task tracking application built in Unity using AR Foundation, C#, TextMeshPro, and Firebase. Users authenticate into their account, choose a task such as reading or exercise, scan a target image in the AR view, and progress through a reward sequence that awards water in milliliters and nectar points while persisting progress in real time.

Distributed Data Architecture (DDA) is central to the application because user progress, selected tasks, and earned rewards must remain synchronized across sessions and reflected in the database immediately after a user claims rewards.

## Firebase Architecture and Services

The project integrates Firebase services through a central manager script (`FirebaseGameManager`) to handle user sessions and database writes:

* **Firebase Authentication:** Manages user sign up, sign in, and active user identification so each player's progress is tied to a specific user record.
* **Firebase Realtime Database:** Stores and updates user progression values and task states in real time as rewards are claimed.
* **Unity C# Integration:** Connects UI buttons, AR scan events, and reward claim actions to `FirebaseGameManager` methods (`AddWater`, `AddNectar`, `ReturnToMainScreenFromAR`, and task selection state).

## Database Schema and Data Flow

The Realtime Database organizes data under user records with fields representing progression resources and task status:

* **User Identifier Key:** Identifies the authenticated user account in the database.
* **Water Value (`waterMl`):** Stores the cumulative water reward total in milliliters.
* **Nectar Value (`nectarPts`):** Stores the cumulative nectar points earned from completing tasks and claiming rewards.
* **Task State (`task` and `completed`):** Tracks the currently selected task (such as `READING` or `EXERCISE`) and whether task completion has been recorded.

Data flows through the application in four main stages:

1. **Authentication and Load:** When a user logs in, `FirebaseGameManager` loads the user's existing profile data from the Realtime Database so the UI reflects their current water, nectar, and task state.
2. **Task Selection:** The user selects a task (`READING`, `EXERCISE`, or default) before entering the AR scanning screen, setting the active task context for reward calculation.
3. **AR Scan and Reward Roll:** `ARRewardScanTrigger` listens for tracked image events in AR Foundation (`trackablesChanged` with `ARTrackablesChangedEventArgs<ARTrackedImage>`) or Editor test triggers, activates the reward screen, and starts `RewardSequence`. `RewardSequence` rolls water and nectar values within the range configured for the active task.
4. **Reward Claim and Real Time Write:** When the user claims the water reward and then claims the nectar reward, `RewardSequence` calls `FirebaseGameManager.Instance.AddWater(...)` and `FirebaseGameManager.Instance.AddNectar(...)`, immediately updating the Realtime Database and displaying the completion panel.

## Key Scripts and DDA Features

* **`FirebaseGameManager.cs`:** Coordinates authentication status, stores the selected task, reads and writes user water and nectar values in the Realtime Database, and handles navigation back to the main screen from the AR view.
* **`ARRewardScanTrigger.cs`:** Subscribes to AR Foundation trackable changes (`ARTrackedImageManager.trackablesChanged`), positions `PlantGRP` at the tracked image transform during live scans or in front of the AR camera during Editor simulation, enables the reward screen, and starts the reward sequence.
* **`RewardSequence.cs`:** Manages task based reward ranges (`READING`, `EXERCISE`, and default), updates item and value `TMP_Text` labels, steps through the bottle and butterfly stages via the claim button, triggers Firebase updates on each claim, hides the AR back button when complete, and reveals the collected rewards panel with a return button.

## Setup and Testing Instructions

1. Open the project in Unity with `MainARScene` loaded and Android set as the active build platform.
2. Ensure Firebase configuration files and AR Foundation / Google ARCore plug in settings are configured for the target device.
3. Connect an Android device with USB debugging enabled or run in the Unity Editor for UI and simulated scan testing.
4. Sign in to a test account, select a task, scan the target image (or run the simulated scan trigger), tap **Claim** for both water and nectar, and confirm the values update in the Firebase Realtime Database console and completion panel.

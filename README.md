# Monitor Wallpaper Tool

An ultra-lightweight Windows tool (around 50KB) that visually displays your monitor layout and allows you to set individual wallpapers for each screen via simple Drag & Drop.

## 🚀 Key Features
*   **Visual Monitor Layout:** Accurately renders the scale, resolution, and physical arrangement (layout) of your monitors, just like Windows Display Settings.
*   **Drag & Drop:** Directly drag an image file and drop it into the corresponding monitor box to instantly set it as the wallpaper.
*   **Ultra-light & Portable:** Built with .NET Framework 4.8 (pre-installed on Win 10/11) and packaged as a single `.exe` file. Copy it to any Windows machine and it runs instantly without any installation (Self-contained).

## 📷 Interface (Demo)
 <img width="785" height="590" alt="image" src="https://github.com/user-attachments/assets/055b2550-450a-42ac-9022-eb095118d796" />

## ⚙️ System Requirements
*   OS: Windows 10 (version 1903 or later) or Windows 11.
*   Environment: .NET Framework 4.8 (Pre-installed by default on most modern Windows systems).

## 🛠️ Usage Instructions
1.  Download the `.exe` file from the **Releases** section of this repository.
2.  Open the application. The interface will automatically scan and display your current monitor layout (Primary and secondary displays).
3.  Drag an image file (supports JPG, PNG, BMP) from File Explorer and drop it onto the monitor box you want to change.
4.  The wallpaper for that specific monitor will update immediately.

## 👨‍💻 Build from Source
If you want to compile the application yourself:
1.  Clone this repository:
    ```bash
    git clone https://github.com/zenoue/WallSheep.git
    ```
2.  Open Terminal / CMD in the directory containing the `.csproj` file.
3.  Run the build command:
    ```cmd
    dotnet build -c Release
    ```
4.  Grab the ready-to-run executable at: `bin\Release\net48\`.

## 🧠 Technical Details
*   **Language & Platform:** C# / WinForms / .NET 4.8.
*   **API System:** Uses the `IDesktopWallpaper` COM Interface (Windows API) to route and change wallpapers for individual monitor IDs based on system coordinates (Virtual Screen Bounds) mapped to the UI.

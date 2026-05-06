#  WinForms 現代化音效播放器

這是一個基於 C# WinForms 開發的音訊播放器。
透過引入強大的 `NAudio` 函式庫，突破了原生 `System.Media.SoundPlayer` 的限制，實現了現代化且流暢的播放體驗，並解決了藍牙設備連線不穩定的問題。

##  核心功能

*   **平滑進度條**：使用毫秒級更新頻率，進度條移動絲順，無卡頓感。
*   **進度控制**：
    *   支援滑鼠拖拉進度條
    *   支援點擊進度條任意位置直接跳轉
*   **播放控制**：
    *   支援單曲「重複播放」模式。
    *   圖示化「暫停 / 繼續播放」按鈕切換。
*   **藍牙設備高相容性**：底層採用 Windows Audio Session API (**WASAPI**)，即使藍牙耳機在不同模式（如立體聲/免持通話）間切換，播放依然穩定不斷線。

##  技術與依賴套件

*   **開發環境**：Visual Studio (C# Windows Forms 應用程式)
*   **核心音訊引擎**：[NAudio](https://github.com/naudio/NAudio) (透過 NuGet 安裝)

##  快速開始

### 1. 取得專案與安裝套件
1. 將此專案 Clone 或下載到本地端並透過 Visual Studio 開啟。
2. 在 Visual Studio 中點選 **「專案」** -> **「管理 NuGet 套件」**。
3. 搜尋並安裝 **`NAudio`**。

### 2. 準備圖示資源
若要啟用「播放/暫停」按鈕的圖示切換功能，請確保已將圖示加入專案資源：
1. 準備兩張圖片（例如 `play_icon.png` 與 `pause_icon.png`）。
2. 至 **「專案屬性」** -> **「資源」** 中加入這些圖片。

### 3. 編譯與執行
按下 `F5` 或點擊「開始」即可編譯並執行應用程式。點擊「瀏覽」選擇本機端的音檔即可開始播放！
<img width="490" height="252" alt="image" src="https://github.com/user-attachments/assets/b6c58c9c-4ed4-43e7-a63e-5dfff0308e7c" />


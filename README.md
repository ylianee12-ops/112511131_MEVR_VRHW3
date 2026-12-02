# \# VR HW3｜Unity VR ↔ Arduino UNO

# 

# 使用 Windows 上的 Unity 6.3 LTS 與 Arduino UNO，透過 USB Serial（9600 baud）雙向通訊。

# 

# \- \*\*實體 → VR\*\*：轉動可變電阻，UNO 讀取 `A0`，VR 面板上的黃色指針跟著轉動。

# \- \*\*VR → 實體\*\*：按 VR 面板上的 ON／OFF，控制 UNO 的內建 LED。UNO 回傳確認訊息，並每秒回報 LED 狀態和運行時間。

# 

# \## 檔案

# 

# \- `VR3\_Serial/VR3\_Serial.ino` — Arduino 程式

# \- `VR3Serial.cs` — Unity 序列通訊、狀態文字與指針控制

# 

# 此 Repo 提供程式和接線說明。Unity 場景 `VR3` 及房間素材位於原本的 `VR Room Project`。

# 

# \## 接線與操作

# 

# 1\. 可變電阻中間腳接 UNO `A0`，兩側外腳分別接 `5V` 和 `GND`。將 UNO 透過 USB 接到 Windows 電腦。

# 2\. 上傳 Arduino 程式。可先用 Serial Monitor（9600 baud）確認 `POT` 讀值會隨旋鈕改變，再關閉 Serial Monitor 釋放 COM 埠。

# 3\. 在 Unity 使用 Windows 平台與 `.NET Framework`。開啟 `VR3` 場景，確認 `VR3Serial` 的 \*\*Port Name\*\* 與裝置管理員顯示的 COM 埠一致。

# 4\. `VR3Serial` 的 \*\*Status Text\*\* 綁定 `UNO Status Text`，\*\*Pot Needle\*\* 綁定黃色指針。面板 ON／OFF 按鈕分別呼叫 `LedOn()`／`LedOff()`。

# 5\. 按 \*\*Play → OK\*\*。轉動旋鈕確認指針跟著轉，再按 ON／OFF 確認實體 LED 亮滅。

# 


```markdown
# VR HW3｜Unity VR ↔ Arduino UNO

本作業使用 Windows 上的 Unity 6.3 LTS 與 Arduino UNO，透過 USB Serial（9600 baud）進行雙向通訊。

- **實體 → VR**：轉動可變電阻，Arduino UNO 讀取 `A0`，VR 面板上的黃色指針跟著轉動。
- **VR → 實體**：按 VR 面板上的 ON／OFF，控制 Arduino UNO 的內建 LED。Arduino 會回傳確認訊息，並每秒回報 LED 狀態與運行時間。

## 檔案

- `VR3_Serial/VR3_Serial.ino` 是 Arduino 程式。
- `VR3Serial.cs` 負責 Unity 的序列通訊、狀態文字和指針控制。

此 Repo 提供程式和接線說明。Unity 場景 `VR3` 及房間素材位於原本的 `VR Room Project`。

## 接線與操作

1. 將可變電阻的中間腳接到 UNO 的 `A0`，兩側外腳分別接到 `5V` 和 `GND`。用 USB 線把 UNO 接到 Windows 電腦。
2. 上傳 Arduino 程式。可先用 Serial Monitor（9600 baud）確認轉動旋鈕時 `POT` 讀值會在 `0–1023` 之間變化。測完後關閉 Serial Monitor，讓 Unity 能開啟 COM 埠。
3. 在 Unity 使用 Windows 平台與 `.NET Framework`，開啟 `VR3` 場景。確認 `VR3Serial` 的 **Port Name** 與 Windows 裝置管理員顯示的 COM 埠一致。
4. 在 `VR3Serial` 元件中，將 **Status Text** 綁定到 `UNO Status Text`，將 **Pot Needle** 綁定到黃色指針。面板上的 ON／OFF 按鈕分別呼叫 `LedOn()` 和 `LedOff()`。
5. 按 **Play**，再按歡迎面板上的 **OK**。轉動可變電阻，確認 VR 指針跟著轉動。按 ON／OFF，確認 UNO 的內建 LED 亮滅，並查看面板上的狀態回報。
```
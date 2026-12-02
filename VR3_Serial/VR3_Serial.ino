bool ledOn = false;
unsigned long lastReportMs = 0;
unsigned long lastPotMs = 0;

void setup() {
  pinMode(LED_BUILTIN, OUTPUT);
  digitalWrite(LED_BUILTIN, LOW);
  Serial.begin(9600);
}

void loop() {
  // 收到 1 或 0，就控制內建 LED 並回覆 Unity。
  while (Serial.available() > 0) {
    int command = Serial.read();
    if (command != '1' && command != '0') {
      continue;
    }

    ledOn = (command == '1');
    digitalWrite(LED_BUILTIN, ledOn ? HIGH : LOW);
    Serial.print("ACK:LED=");
    Serial.println(ledOn ? 1 : 0);
  }

  unsigned long now = millis();

  // 每秒回報 LED 狀態和運行時間。
  if (now - lastReportMs >= 1000UL) {
    lastReportMs = now;
    Serial.print("STATE:LED=");
    Serial.print(ledOn ? 1 : 0);
    Serial.print(",UPTIME_MS=");
    Serial.println(now);
  }

  // 每 100 毫秒回報一次旋鈕讀值。
  if (now - lastPotMs >= 100UL) {
    lastPotMs = now;
    Serial.print("POT:");
    Serial.println(analogRead(A0));
  }
}
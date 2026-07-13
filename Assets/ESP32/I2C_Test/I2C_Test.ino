#include <Wire.h>

void scanBus(int sda, int scl)
{
  Wire.begin(sda, scl);

  Serial.println();
  Serial.printf("Scanning SDA=%d SCL=%d\n", sda, scl);

  bool found = false;

  for (byte addr = 1; addr < 127; addr++)
  {
    Wire.beginTransmission(addr);

    if (Wire.endTransmission() == 0)
    {
      Serial.print("Found device at 0x");

      if (addr < 16)
        Serial.print("0");

      Serial.println(addr, HEX);

      found = true;
    }
  }

  if (!found)
    Serial.println("No devices found.");

  Wire.end();
}

void setup()
{
  Serial.begin(115200);
  delay(1000);

  scanBus(8, 9);
  scanBus(17, 18);
  scanBus(1, 2);
}

void loop()
{
}
#include <Wire.h>

void scanPins(int sda, int scl)
{
    Wire.end();
    delay(10);

    Wire.begin(sda, scl);
    delay(20);

    byte count = 0;

    for (byte address = 1; address < 127; address++)
    {
        Wire.beginTransmission(address);

        if (Wire.endTransmission() == 0)
        {
            Serial.print("FOUND DEVICE at 0x");
            if (address < 16) Serial.print("0");
            Serial.print(address, HEX);
            Serial.print("  SDA=");
            Serial.print(sda);
            Serial.print("  SCL=");
            Serial.println(scl);

            count++;
        }
    }

    if (count > 0)
        Serial.println("----------------------------");
}

void setup()
{
    Serial.begin(115200);
    delay(2000);

    Serial.println();
    Serial.println("=================================");
    Serial.println("ESP32-S3 COMPLETE I2C PIN SCAN");
    Serial.println("=================================");

    int pins[] =
    {
        1,2,3,4,5,6,7,8,9,10,
        11,12,13,14,15,16,17,18,
        19,20,21
    };

    int total = sizeof(pins) / sizeof(pins[0]);

    for (int i = 0; i < total; i++)
    {
        for (int j = 0; j < total; j++)
        {
            if (i == j)
                continue;

            scanPins(pins[i], pins[j]);
        }
    }

    Serial.println();
    Serial.println("SCAN FINISHED");
}

void loop()
{
}
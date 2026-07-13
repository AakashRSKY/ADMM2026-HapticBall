#include <Wire.h>
#include <Adafruit_DRV2605.h>

Adafruit_DRV2605 drv;

#define SDA_PIN 8
#define SCL_PIN 9

void setup()
{
    Serial.begin(115200);

    Wire.begin(SDA_PIN, SCL_PIN);

    Serial.println();
    Serial.println("================================");
    Serial.println("DRV2605 Test");
    Serial.println("================================");

    if (!drv.begin())
    {
        Serial.println("ERROR: DRV2605 not found!");
        while (1)
            delay(10);
    }

    Serial.println("DRV2605 detected!");

    drv.selectLibrary(1);

    // Configure for ERM motor
    drv.useERM();

    Serial.println("Ready.");
}

void loop()
{
    Serial.println("Playing effect...");

    drv.setWaveform(0, 1);   // Strong click
    drv.setWaveform(1, 0);   // End sequence
    drv.go();

    delay(2000);
}
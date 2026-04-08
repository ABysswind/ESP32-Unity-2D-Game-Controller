#include <BleGamepad.h>

BleGamepadConfiguration bleGamepadConfig; 

BleGamepad bleGamepad("ESP32_WROVER_Lite", "Manufacturer", 100);

const int PIN_LEFT  = 2;
const int PIN_RIGHT = 12;
const int PIN_JUMP  = 13;

void setup() {
    bleGamepadConfig.setAutoReport(true);
    bleGamepadConfig.setButtonCount(8);  
    bleGamepadConfig.setHatSwitchCount(0); 
    bleGamepadConfig.setWhichAxes(false, false, false, false, false, false, false, false); 

    bleGamepad.begin(&bleGamepadConfig);

    pinMode(PIN_LEFT,  INPUT_PULLUP);
    pinMode(PIN_RIGHT, INPUT_PULLUP);
    pinMode(PIN_JUMP,  INPUT_PULLUP);
}

void loop() {
    if (bleGamepad.isConnected()) {
        if (digitalRead(PIN_LEFT) == LOW)  bleGamepad.press(BUTTON_1); else bleGamepad.release(BUTTON_1);
        if (digitalRead(PIN_RIGHT) == LOW) bleGamepad.press(BUTTON_2); else bleGamepad.release(BUTTON_2);
        if (digitalRead(PIN_JUMP) == LOW)  bleGamepad.press(BUTTON_3); else bleGamepad.release(BUTTON_3);
    }
    delay(10);
}
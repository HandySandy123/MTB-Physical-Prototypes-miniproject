#include "Wire.h"
#include "MiniTrackball.h"


#define DEFAULT_TRACKBALL_ADDR 0x4A

MiniTrackBall miniTrackball;
uint8_t trackballAddr = DEFAULT_TRACKBALL_ADDR;
float delta = 0.5;
float X;
float Y;
float yMax = 5;
float lastX = 0.0;
float lastY = 0.0;
int Up, Down, Left, Right;
bool connected = false;
unsigned long last_time = 0;

int LightSensor = A0;
int sensorValue;

void setup() {
  pinMode(LightSensor, OUTPUT);
  
  Serial.begin(115200);
  Wire.begin();
  delay(500);  // Give time for Serial monitor
  Serial.println(F("Done!"));
  //miniTrackball.SetLedMode(LED_BREATHING_ALL);
  while (!Serial) {}
}

void loop() {

  sensorValue = analogRead(A0);

  switch (Serial.read()) {
    case 'C':
      connected = true;
      Serial.print("ready: ");
      Serial.println(connected);
      break;
    case 'X':
      Serial.print("Shutting down");
      connected = false;
      break;
    case 'R':
      Serial.print("Resetting");
      Y = 0;
      X = 0;
      break;
  }
  
  setLED();

  if (connected) {
    setPosition();
  }
}

void setLED(){
  if(sensorValue > 5) {
    miniTrackball.SetLedMode(LED_ALWAYS_OFF);
    delay(50);
  } else {
    miniTrackball.SetLedMode(LED_BREATHING_ALL);
    delay(50);
  }
}

void setPosition() {
  Up = miniTrackball.ReadByte(MOTION_REG_UP);
  Down = -miniTrackball.ReadByte(MOTION_REG_DOWN);
  Right = miniTrackball.ReadByte(MOTION_REG_RIGHT);
  Left = -miniTrackball.ReadByte(MOTION_REG_LEFT);

  X = limit(Right, Left, PI*2);
  Y = limit(Up, Down, yMax);

  if(lastX != X || lastY != Y){
    lastX = X;
    lastY = Y;
    Serial.print("X: ");
    Serial.print(X);
    Serial.print(" ");
    Serial.print("Y: ");
    Serial.print(Y);
    Serial.println(" ");
  }
  
  delay(100);
}

float limit(int right, int left, float max){
  float x = (right + left) * delta;
  if (x >= max){
    return max;
  }  else {
    return x;
  }
}



#include "MiniTrackball.h"

#include "Wire.h"

/*  ---------------------------------------------------------------------------------------//
    Write one byte into register
*/
void MiniTrackBall::WriteByte(uint8_t Reg, uint8_t Value) {
    Wire.beginTransmission(DeAddr);
    Wire.write(WriteMode);
    Wire.write(Reg);
    Wire.write(Value);
    Wire.endTransmission();
}

/*  ---------------------------------------------------------------------------------------//
    Write N byte into register
*/
void MiniTrackBall::WriteNByte(uint8_t Reg, uint8_t* Value, uint8_t len) {
    Wire.beginTransmission(DeAddr);
    Wire.write(WriteMode);
    Wire.write(Reg);
    for (int i = 0; i < len; i++) {
        Wire.write(Value[i]);
    }
    Wire.endTransmission();
}

/*  ---------------------------------------------------------------------------------------//
    Write one word(4 bytes,32 bits) into register ,the register address must be continuous
*/
void MiniTrackBall::WriteOneWord(uint8_t Reg, uint32_t Value) {
    uint8_t tmp[4] = {0};
    tmp[0] = (Value >> 0) & 0XFF;
    tmp[1] = (Value >> 8) & 0XFF;
    tmp[2] = (Value >> 16) & 0XFF;
    tmp[3] = (Value >> 24) & 0XFF;
    WriteNByte(Reg, tmp, 4);
}


/*  ---------------------------------------------------------------------------------------//
    Write half word(2 bytes,16 bits) into register ,the register address must be continuous
*/
void MiniTrackBall::WriteHalfWord(uint8_t Reg, uint16_t Value) {
    uint8_t tmp[2] = {0};
    tmp[0] = (Value >> 0) & 0XFF;
    tmp[1] = (Value >> 8) & 0XFF;
    WriteNByte(Reg, tmp, 2);
}

/*  ---------------------------------------------------------------------------------------//
    Read one byte from register
*/
uint8_t MiniTrackBall::ReadByte(uint8_t Reg) {
    Wire.beginTransmission(DeAddr);
    Wire.write(ReadMode);
    Wire.write(Reg);
    Wire.write(1);
    Wire.endTransmission();
    Wire.requestFrom(DeAddr, 1);
    return Wire.read();
}
/*  ---------------------------------------------------------------------------------------//
    Read half word from register
*/
uint16_t MiniTrackBall::ReadHalfWord(uint8_t Reg) {
    uint16_t tmp;
    tmp = ReadByte(Reg);
    tmp |= ((uint16_t)ReadByte(Reg + 1)) << 8;
    return tmp;
}
/*  ---------------------------------------------------------------------------------------//
    Read one word from register
*/
uint32_t MiniTrackBall::ReadOneWord(uint8_t Reg) {
    uint32_t tmp;
    tmp = ReadByte(Reg);
    tmp |= ((uint32_t)ReadByte(Reg + 1)) << 8;
    tmp |= ((uint32_t)ReadByte(Reg + 2)) << 16;
    tmp |= ((uint32_t)ReadByte(Reg + 3)) << 24;
    return tmp;
}

/*  ---------------------------------------------------------------------------------------//
    Set LED mode ,reference to the enum type LED_MODE
*/
void MiniTrackBall::SetLedMode(uint8_t LED_MODE) {
    WriteByte(CONFIG_REG_LED_MODE, LED_MODE);
}

/*  ---------------------------------------------------------------------------------------//
    Set all config to default value
*/
void MiniTrackBall::SetDefault(void) {
    unsigned char Zero[] = {0, 0, 0, 0};
    WriteNByte(CONFIG_REG_VALID, Zero, 4);
    delay(100);
}

/****************************************************************
    Function Name: GetTrackData
    Description:  Get the track data on removable, include up, down, left, right, click.
    Parameters: array data[], the number of elements is greater than or equal to 5 which used to store data.
    Return: none
****************************************************************/
void MiniTrackBall::GetTrackData(uint8_t data[]) {
    data[0] = ReadByte(MOTION_REG_UP);
    data[1] = ReadByte(MOTION_REG_DOWN);
    data[2] = ReadByte(MOTION_REG_LEFT);
    data[3] = ReadByte(MOTION_REG_RIGHT);
    data[4] = ReadByte(MOTION_REG_CONFIRM);
}
# rygt7-moza-pedals-tm-base

Workaround for the Axis 0 conflict when using Moza pedals with a Thrustmaster base.

**Note:
The wrapper currently targets VID `0x346E` and PID `0x0003`(moza srp w/ pressure sensor). Other Moza pedal models may work, but may need their PID and HID report layout added to the source before compiling.

## Setup

1. Install and configure vJoy.
2. Download the ZIP from Releases.
3. Edit `rygt.bat` and change the paths to `VjoyWrapper.exe` and `RyGT7.exe`.
4. Run `rygt.bat`.
5. In RyGT7, bind the pedals to the vJoy axes. Leave the physical Moza pedals unbound.

The batch file hides the Moza device from SDL and starts the vJoy wrapper before launching RyGT7.


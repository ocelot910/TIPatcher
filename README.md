# TIPatcher
"Patches" TI Nspire CX Software, permanently

### Supported editions

- TI Nspire CX Student Software
- TI Nspire CX CAS Student Software
- TI Nspire CX Teacher Software
- TI Nspire CX CAS Teacher Software

## Prerequisites
- A computer running Windows or Linux
  - On MacOS? Use [TIKeygen](https://ocelot910.github.io/TIKeygen/) instead.

## How to use

### Windows
1) Install the [TI Nspire CX CAS Student Software](https://education.ti.com/en/software/details/en/36BE84F974E940C78502AA47492887AB/ti-nspirecxcas_pc_full), or other variants (e.g. Teacher Edition)
2) Download the latest release (`patcher-windows.exe`) from [Releases](https://github.com/ocelot910/TIPatcher/releases)
3) Run `TIPatcher.exe` and follow the instructions given

### Linux
*Tested on Ubuntu 24.02 VM and Fedora WSL* 
1) Download and install [Wine](https://www.winehq.org/)
2) Download and install the [TI Nspire CX CAS Student Software](https://education.ti.com/en/software/details/en/36BE84F974E940C78502AA47492887AB/ti-nspirecxcas_pc_full) for Windows, and install it through Wine
3) Download the latest release (patcher-linux) from [Releases](https://github.com/ocelot910/TIPatcher/releases)
5) Run `chmod +x TIPatcher` and then `./TIPatcher`. When it asks to copy the patched file, input 'y'
6) Done! As long as you don't update the TI Nspire CX CAS Student Software, it will remain activated  
**Note**: If the font is missing (renders as boxes), then install Microsoft Core Fonts:
`sudo apt install ttf-mscorefonts-installer`

## Credits
[JavaResolver](https://github.com/Washi1337/JavaResolver) - Library used for patching Java instructions, which allows the patcher to work without a Java installation

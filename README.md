# PhotoSorter

A small command-line utility for organizing photos into date-based folders.

## Features
- Scans a folder for **JPG, JPEG, PNG** images
- Detects photo date from:
  1. **EXIF metadata** (`DateTimeOriginal`, `DateTimeDigitized`, `DateTime`)
  2. **Filename pattern** (`YYYYMMDD`, `YYYY-MM-DD`, `YYYY_MM_DD`)
  3. **File modification time** (fallback)
- Creates subfolders in format `yyyy-MM-dd` and moves images there
- Automatically avoids filename collisions (`photo (1).jpg`, `photo (2).jpg`, …)

## Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer)
- [MetadataExtractor](https://www.nuget.org/packages/MetadataExtractor) NuGet package

## Installation
Clone the repository and restore dependencies:

```bash
git clone https://github.com/<your-username>/PhotoSorter.git
cd PhotoSorter
dotnet restore
# Number to Words Converter

A C# Windows Forms app that spells out whole numbers in English as you type.

![Number to Words Converter showing 2026 as Two Thousand Twenty Six](docs/converter.png)

| Input | Output |
| --- | --- |
| 0 | Zero |
| 205 | Two Hundred Five |
| 2026 | Two Thousand Twenty Six |
| 1000000001 | One Billion One |

## Run from source

1. On Windows, install Visual Studio with the **.NET desktop development** workload and the **.NET Framework 4.8 targeting pack**.
2. Select **Code > Download ZIP** on GitHub and extract the archive.
3. Open **NumberToWordsConverter.sln** in Visual Studio.
4. Press **Ctrl+F5** to build and run the app.

## Using the converter

Enter up to 10 digits, from **0** to **9,999,999,999**, without commas, spaces, signs, or decimal points. The result updates immediately. Clearing the field resets the result to **Zero**.

The app runs offline and uses only .NET Framework libraries.

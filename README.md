# AgriFresh - Billing Application

A cross-platform billing and inventory management application built with .NET 8 and Avalonia UI.

## Features

- 🧾 **Quick Bill** - Create bills/invoices quickly
- 👥 **Customer Management** - Add, edit, delete customers
- 📦 **Product Management** - Manage inventory and products
- 📜 **Order Details** - View all orders with payment status tracking
- 📝 **Notes** - Take notes with calculator utility
- 📊 **Dashboard** - Business statistics and insights
- 🖨️ **Invoice Printing** - Generate PDF invoices
- 📤 **Export** - Export data to CSV

## Tech Stack

- **.NET 8** - Cross-platform framework
- **Avalonia UI** - Cross-platform UI framework
- **Entity Framework Core** - Database ORM
- **SQLite** - Local database
- **CommunityToolkit.Mvvm** - MVVM pattern

## Requirements

- .NET 8 SDK or later
- Windows 10/11, macOS, or Linux

## Installation

### From Source

```bash
# Clone the repository
git clone https://github.com/Ranjith-H7/agriFresh.git
cd agriFresh

# Restore packages
dotnet restore

# Run the application
dotnet run
```

### Build Executable

```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish/windows

# macOS (Apple Silicon)
dotnet publish -c Release -r osx-arm64 --self-contained true -o ./publish/macos

# macOS (Intel)
dotnet publish -c Release -r osx-x64 --self-contained true -o ./publish/macos-intel

# Linux
dotnet publish -c Release -r linux-x64 --self-contained true -o ./publish/linux
```

## Screenshots

*Coming soon*

## License

MIT License

## Author

Ranjith H

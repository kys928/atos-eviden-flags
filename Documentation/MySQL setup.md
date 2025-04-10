
# Part 1: Installing MySQL Server

### Windows Installation

### 1️. Download MySQL Server
- Go to the [MySQL Download Page](https://dev.mysql.com/downloads/mysql/)   
- Select Windows Installer (Choose the "Web" or "Full" installer).  

### 2️. Install MySQL
- Open the installer and choose "Custom" installation.   
- Select:
  - MySQL Server (Latest version)
  - MySQL Workbench (GUI to manage databases)  
- Click Next -> Install.  

### 3️. Configure MySQL
- Select Standalone MySQL Server  
- Choose "Development Computer" (or "Server" for production)  
- Set Root Password
- Configure as:
  - Port: 3306
  - Authentication: Use Strong Password Encryption 

- Click Execute to apply settings.  

### 4. Verify Installation
Open Command Prompt (cmd) and run:
```
mysql -u root -p
```
- Enter the root password   
- If you see (mysql>), installation is successful

### macOS Installation

### 0. Install Homebrew (if not installed)
```
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
```
After installation, follow any instructions to add Homebrew to your shell profile (e.g., .zprofile or .bash_profile).

### 1️. Install MySQL via Homebrew
```
brew install mysql
```

### 2️. Start MySQL Server
```
brew services start mysql
```

### 3️. Secure MySQL Installation
```
mysql_secure_installation
```
- Set a root password
- Remove anonymous users  
- Disable remote root login

### 4️.Test MySQL
```
mysql -u root -p
```
If you see (mysql>), MySQL is working

### Linux (Ubuntu) Installation

### 1️. Install MySQL Server
```
sudo apt update
sudo apt install mysql-server
```

### 2️. Start MySQL
```
sudo systemctl start mysql
```

### 3️. Secure MySQL
```
sudo mysql_secure_installation
```

- Follow the setup process

### 4️. Test MySQL
```
mysql -u root -p
```

# Part 2: Installing Pomelo Entity Framework Core

## What is Pomelo?
Pomelo.EntityFrameworkCore.MySql is an Entity Framework Core (EF Core) provider that allows C# applications to communicate with MySQL databases.

### 1️. Install Pomelo in a .NET Project
Run this in Terminal / Command Prompt:
```
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

### 2️. Add Connection String to appsettings.json
In ASP.NET Core, edit appsettings.json:
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=my_db;User=root;Password=my_password;"
  }
}
```
Replace my_db, root, and my_password with your database credentials.  

### ️3. Run Migrations
```
dotnet ef migrations add InitialCreate
dotnet ef database update
```
Now, EF Core will create your database tables automatically

# Part 3: Enabling Remote Access to MySQL

By default, MySQL only allows local connections (localhost). To allow other devices or servers to connect, follow these steps:

## 1️. Allow Remote Connections in MySQL Config
Edit MySQL config:   

### Windows
- Open C:\ProgramData\MySQL\MySQL Server x.x\my.ini
- Find:
  ```
  bind-address = 127.0.0.1
  ```
- Change to:
  ```
  bind-address = 0.0.0.0
  ```

### macOS/Linux
- Open MySQL config:
  ```
  sudo nano /etc/mysql/mysql.conf.d/mysqld.cnf
  ```
- Find:
  ```
  bind-address = 127.0.0.1
  ```
- Change to:
  ```
  bind-address = 0.0.0.0
  ```
- Save & Exit (CTRL+X, then Y, then Enter).

### 2️. Restart MySQL
Linux/macOS
```
sudo systemctl restart mysql
```
Windows
```
net stop mysql && net start mysql
```

## 3️. Grant Remote Access to a User
By default, MySQL users are only allowed to connect from localhost.   
To allow remote access:

```
CREATE USER 'your_user'@'%' IDENTIFIED BY 'your_password';
GRANT ALL PRIVILEGES ON your_database.* TO 'your_user'@'%' WITH GRANT OPTION;
FLUSH PRIVILEGES;
```
- Replace your_user and your_password with actual credentials.   
- % allows access from any IP (for security, replace % with a specific IP).  

## 4️. Open Port 3306 in the Firewall
### Windows
- Open Windows Defender Firewall   
- Go to Inbound Rules -> New Rule  
- Select Port -> TCP 3306 -> Allow 

### Linux/macOS
```
sudo ufw allow 3306/tcp
sudo ufw reload
```
# Final Test: Connect from Another Device
Try connecting from another computer:
```
mysql -u your_user -p -h your_mysql_server_ip
```
If you can log in, remote access is now working

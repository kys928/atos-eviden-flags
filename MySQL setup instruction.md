# MySQL Installation Guide for Windows

This document provides a comprehensive, step-by-step guide to download, install, and configure MySQL. It includes instructions to create a root account and a database named `atosevidendb`.

---

## 1. Download MySQL Installer

1.  Go to the official MySQL website:
    [https://dev.mysql.com/downloads/installer/](https://dev.mysql.com/downloads/installer/)
2.  Select the **MySQL Installer for Windows**.
3.  Choose the **MySQL Installer (Full)** package (e.g., `mysql-installer-community-*.msi`).
4.  Click **Download**. You can skip signing up or logging in by clicking "No thanks, just start my download."

## 2. Run the Installer

1.  Open the downloaded `.msi` file.
2.  When prompted for the "Setup Type," choose **"Developer Default"** (recommended for most users as it includes MySQL Workbench and other tools) or **"Server only"** if you just need the MySQL Server.
3.  Click **Next** to proceed. The installer will check for any missing software dependencies.
4.  If prompted to accept and install missing software components, accept and allow the installer to install them.

## 3. Install MySQL Server

1.  On the "Installation" screen, ensure **MySQL Server** and any other desired components are selected.
2.  Click **Next**, then click **Execute** to start the installation of the selected components.
3.  Wait for all items to complete their installation, then click **Next**.

## 4. Configure MySQL Server

This is a crucial step where you'll set up your root password.

1.  On the "Product Configuration" screen, choose **Standalone MySQL Server / Classic MySQL Replication** (default).
2.  Click **Next**.
3.  On the "Type and Networking" screen, keep the default port (3306) and ensure "Open Firewall port for network access" is checked.
4.  Click **Next**.
5.  On the "Authentication Method" screen, it's highly recommended to choose **"Use Strong Password Encryption for Authentication (RECOMMENDED)"**.
6.  Click **Next**.
7.  On the "Accounts and Roles" screen:
    * **MySQL Root Password:** Enter and confirm a **strong password** for your MySQL `root` user. This is the main administrative password for your MySQL server, so **remember it well!**
    * (Optional) You can add additional MySQL user accounts here if needed, but for this guide, we are focusing on the root account.
8.  Click **Next**.
9.  On the "Windows Service" screen, keep "Configure MySQL as a Windows Service" checked and "Start MySQL Server at System Startup" enabled for convenience.
10. Click **Next**.
11. On the "Apply Configuration" screen, click **Execute** to apply all the chosen configurations. Wait for all steps to complete successfully.

## 5. Complete Installation

1.  Click **Finish** when the configuration is done.
2.  Click **Next** on the final "Installation Complete" screen.
3.  Click **Finish** to exit the installer.
4.  You can now open the **MySQL Command Line Client** (found in your Start Menu under MySQL) or **MySQL Workbench** (if you chose "Developer Default") to interact with your MySQL server.

## 6. Create the `atosevidendb` Database

1.  Open the **MySQL Command Line Client**.
2.  When prompted for "Enter password:", type the **root password** you set during the installation and press Enter.
3.  Once logged in, you'll see the `mysql>` prompt. Run the following SQL command to create your database:

    ```sql
    CREATE DATABASE atosevidendb;
    ```

4.  (Optional) You can verify the database was created by listing all databases:

    ```sql
    SHOW DATABASES;
    ```
    You should see `atosevidendb` in the list.

# MySQL Installation Guide for Linux (Ubuntu/Debian)
---
## 1. Install MySQL Server

Now, install the MySQL Server package. The apt package manager will handle all dependencies.

```bash
sudo apt install mysql-server
```

> **Note**:  
> During the installation, you might or might not be prompted to set a root password.  
> Modern Debian/Ubuntu installations often configure MySQL's root user to authenticate using the `auth_socket` plugin.  
> This means the system's root user can log into MySQL without a password.  
> We will explicitly set a password and secure the installation in the next step.

---

## 2. Secure MySQL Installation

After the installation is complete, it's crucial to run the MySQL security script. This interactive script helps improve the security of your MySQL installation by:

- Setting a strong password for the MySQL root user.  
- Removing anonymous user accounts.  
- Disallowing remote root login (recommended for most setups).  
- Removing the test database.  
- Reloading the privilege tables to apply changes.

Run the script from your terminal:

```bash
sudo mysql_secure_installation
```

Follow the prompts carefully:

- **VALIDATE PASSWORD COMPONENT? (Y/n):** Choose `Y`. For production systems, select `MEDIUM` or `STRONG`.
- **Change the root password? (Y/n):** Choose `Y` to set a secure root password.
- **Remove anonymous users? (Y/n):** Choose `Y`.
- **Disallow root login remotely? (Y/n):** Choose `Y`.
- **Remove test database and access to it? (Y/n):** Choose `Y`.
- **Reload privilege tables now? (Y/n):** Choose `Y`.

---

## 3. Create the `atosevidendb` Database

Now that MySQL is installed and secured, you can proceed to create your `atosevidendb` database.

Log in to MySQL as the root user:

```bash
mysql -u root -p
```

When prompted, enter the root password you set earlier.

Once inside the MySQL shell (`mysql>` prompt), run:

```sql
CREATE DATABASE atosevidendb;
```

To confirm the database was created:

```sql
SHOW DATABASES;
```

You should see `atosevidendb` listed.
---

You have now successfully installed MySQL, secured the root account with a password, and created the `atosevidendb` database on your Linux system!

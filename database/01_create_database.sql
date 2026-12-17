/* ============================================================
   Sabra for Spare Parts - 01: create the database
   ------------------------------------------------------------
   Run order: 01 -> 02 -> 03   (04 is optional, see that file)
   Requires : SQL Server 2019 or newer (compatibility level 160)
   ------------------------------------------------------------
   Data files are left at the SQL Server default data directory,
   so the script works on any machine without editing paths.
   To put the files elsewhere, add a normal ON PRIMARY (...) clause
   to the CREATE DATABASE statement below.
   ============================================================ */
SET NOCOUNT ON;
GO
IF DB_ID(N'SabraForSparePartsDatabase') IS NULL
BEGIN
    CREATE DATABASE [SabraForSparePartsDatabase];
END
GO
USE [SabraForSparePartsDatabase];
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET COMPATIBILITY_LEVEL = 160
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ANSI_NULL_DEFAULT OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ANSI_NULLS OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ANSI_PADDING OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ANSI_WARNINGS OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ARITHABORT OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET AUTO_CLOSE OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET AUTO_SHRINK OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET AUTO_UPDATE_STATISTICS ON
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET CURSOR_CLOSE_ON_COMMIT OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET CURSOR_DEFAULT  GLOBAL
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET CONCAT_NULL_YIELDS_NULL OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET NUMERIC_ROUNDABORT OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET QUOTED_IDENTIFIER OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET RECURSIVE_TRIGGERS OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET  ENABLE_BROKER
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET AUTO_UPDATE_STATISTICS_ASYNC OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET DATE_CORRELATION_OPTIMIZATION OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET TRUSTWORTHY OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ALLOW_SNAPSHOT_ISOLATION OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET PARAMETERIZATION SIMPLE
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET READ_COMMITTED_SNAPSHOT OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET HONOR_BROKER_PRIORITY OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET RECOVERY FULL
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET  MULTI_USER
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET PAGE_VERIFY CHECKSUM
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET DB_CHAINING OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF )
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET TARGET_RECOVERY_TIME = 60 SECONDS
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET DELAYED_DURABILITY = DISABLED
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET ACCELERATED_DATABASE_RECOVERY = OFF
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET QUERY_STORE = ON
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO

ALTER DATABASE [SabraForSparePartsDatabase] SET  READ_WRITE
GO

EXEC sys.sp_db_vardecimal_storage_format N'SabraForSparePartsDatabase', N'ON'
GO

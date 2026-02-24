using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using log4net;
using PrinterSmart.Db;
using PrinterSmart.Models;

namespace PrinterSmart.Services;

internal class PrinterFileService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterFileService));

    public static string GetFilePath(string filename, string extension)
    {
        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var folderPath = Path.Combine(desktopPath, "PrinterSmart");
        try
        {
            return CreateFilePath(folderPath, filename, extension);
        }
        catch (Exception ex)
        {
            Log.Error("GetFilePath", ex);
            desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            folderPath = Path.Combine(desktopPath, "PrinterSmart");
            return CreateFilePath(folderPath, filename, extension);
        }
    }

    private static string CreateFilePath(string folderPath, string filename, string extension)
    {
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
        return GenerateUniqueFileName(folderPath, filename, extension);
    }

    private static string GenerateUniqueFileName(string folderPath, string fileName, string extension)
    {
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        fileName = $"{fileNameWithoutExtension}{extension}";
        var filePath = Path.Combine(folderPath, fileName);
        if (!File.Exists(filePath))
            // 如果文件不存在，则直接返回原始文件名
            return Path.Combine(folderPath, fileName);
        var counter = 1;
        do
        {
            // 生成新的文件名，加上计数器和括号
            fileName = $"{fileNameWithoutExtension} ({counter}){extension}";
            filePath = Path.Combine(folderPath, fileName);
            counter++;
        } while (File.Exists(filePath));

        return filePath;
    }

    public static List<PrinterFile> GetAllPrinterFiles()
    {
        var printerFiles = new List<PrinterFile>();
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM PrinterFiles WHERE Deleted=0";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var winJob = ReadWinJob(reader);
            printerFiles.Add(winJob);
        }

        return printerFiles;
    }

    public static PrinterFile GetPrinterFileById(int id)
    {
        PrinterFile printerFile = null;
        try
        {
            using var connection = MySqLite.GetSmartConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"SELECT * FROM PrinterFiles WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
                printerFile = new PrinterFile
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    DeviceSN = reader["DeviceSN"].ToString(),
                    Code = reader["Code"].ToString(),
                    FileId = Convert.ToInt32(reader["FileId"]),
                    FileUrl = reader["FileUrl"].ToString(),
                    LocalPath = reader["LocalPath"].ToString(),
                    FileName = reader["FileName"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    Status = Convert.ToInt32(reader["Status"]),
                    Deleted = Convert.ToInt32(reader["Deleted"]),
                    Item1 = reader["Item1"].ToString(),
                    Item2 = reader["Item2"].ToString(),
                    Item3 = reader["Item3"].ToString(),
                    Item4 = reader["Item4"].ToString()
                };
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return printerFile;
    }

    public static int InsertPrinterFile(PrinterFile printerFile)
    {
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText =
            @" INSERT OR IGNORE INTO PrinterFiles (Id, DeviceSN, Code, FileId, FileUrl, LocalPath, FileName, CreatedAt, Status, Deleted, Item1, Item2, Item3, Item4)
                     VALUES (@Id, @DeviceSN, @Code, @FileId, @FileUrl, @LocalPath, @FileName, @CreatedAt, @Status, @Deleted, @Item1, @Item2, @Item3, @Item4)";

        AddParameters(command, printerFile);
        return command.ExecuteNonQuery();
    }

    public static int UpdatePrinterFile(PrinterFile printerFile)
    {
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE PrinterFiles 
                     SET DeviceSN = @DeviceSN, 
                         Code = @Code, 
                         FileId = @FileId, 
                         FileUrl = @FileUrl, 
                         LocalPath = @LocalPath, 
                         FileName = @FileName, 
                         CreatedAt = @CreatedAt, 
                         Status = @Status, 
                         Deleted = @Deleted, 
                         Item1 = @Item1, 
                         Item2 = @Item2, 
                         Item3 = @Item3, 
                         Item4 = @Item4
                     WHERE Id = @Id";
        AddParameters(command, printerFile);
        return command.ExecuteNonQuery();
    }

    public static void DeletePrinterFile(int id)
    {
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE PrinterFiles SET Deleted =1 WHERE Id = @Id";
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static PrinterFile ReadWinJob(IDataReader reader)
    {
        var printerFile = new PrinterFile();

        printerFile.Id = Convert.ToInt32(reader["Id"]);
        printerFile.DeviceSN = reader["DeviceSN"].ToString();
        printerFile.Code = reader["Code"].ToString();
        printerFile.FileId = Convert.ToInt32(reader["FileId"]);
        printerFile.FileUrl = reader["FileUrl"].ToString();
        printerFile.LocalPath = reader["LocalPath"].ToString();
        printerFile.FileName = reader["FileName"].ToString();
        printerFile.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
        printerFile.Status = Convert.ToInt32(reader["Status"]);
        printerFile.Deleted = Convert.ToInt32(reader["Deleted"]);
        printerFile.Item1 = reader["Item1"].ToString();
        printerFile.Item2 = reader["Item2"].ToString();
        printerFile.Item3 = reader["Item3"].ToString();
        printerFile.Item4 = reader["Item4"].ToString();

        return printerFile;
    }

    private static void AddParameters(SQLiteCommand command, PrinterFile printerFile)
    {
        command.Parameters.AddWithValue("@Id", printerFile.Id);
        command.Parameters.AddWithValue("@DeviceSN", printerFile.DeviceSN);
        command.Parameters.AddWithValue("@Code", printerFile.Code);
        command.Parameters.AddWithValue("@FileId", printerFile.FileId);
        command.Parameters.AddWithValue("@FileUrl", printerFile.FileUrl);
        command.Parameters.AddWithValue("@LocalPath", printerFile.LocalPath);
        command.Parameters.AddWithValue("@FileName", printerFile.FileName);
        command.Parameters.AddWithValue("@CreatedAt", printerFile.CreatedAt);
        command.Parameters.AddWithValue("@Status", printerFile.Status);
        command.Parameters.AddWithValue("@Deleted", printerFile.Deleted);
        command.Parameters.AddWithValue("@Item1", printerFile.Item1);
        command.Parameters.AddWithValue("@Item2", printerFile.Item2);
        command.Parameters.AddWithValue("@Item3", printerFile.Item3);
        command.Parameters.AddWithValue("@Item4", printerFile.Item4);
    }
}
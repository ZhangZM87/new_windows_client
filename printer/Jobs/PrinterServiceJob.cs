using System;
using log4net;
//using Microsoft.Win32.TaskScheduler;

namespace Printer.Jobs;

internal class PrinterServiceJob
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterServiceJob));

    public static void InitTask()
    {
        try
        {
            //string username = Environment.UserName;
            //// 获取当前用户名称
            //using (TaskService taskService = new TaskService())
            //{
            //    // 创建任务
            //    TaskDefinition taskDefinition = taskService.NewTask();
            //    taskDefinition.RegistrationInfo.Description = "PrinterClientTask";
            //    taskDefinition.Principal.RunLevel = TaskRunLevel.LUA;
            //    taskDefinition.Principal.UserId = "NT AUTHORITY\\SYSTEM";
            //    taskDefinition.Principal.LogonType = TaskLogonType.InteractiveToken;

            //    // 设置触发器
            //    //DailyTrigger dailyTrigger = new DailyTrigger
            //    //{
            //    //StartBoundary = DateTime.Today.AddHours(3) // 每天 3:00 AM 启动
            //    //DaysInterval = 1,
            //    //StartBoundary = DateTime.Now,
            //    //Repetition = new RepetitionPattern(TimeSpan.FromMinutes(2), TimeSpan.Zero)
            //    // };
            //    //taskDefinition.Triggers.Add(dailyTrigger);

            //    LogonTrigger logonTrigger = new LogonTrigger();
            //    taskDefinition.Triggers.Add(logonTrigger);

            //    // 设置操作
            //    string workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            //    string commandPath = Path.Combine(workingDirectory, "PrinterClient.exe");
            //    taskDefinition.Actions.Add(new ExecAction(commandPath));

            //    // 注册任务
            //    taskService.RootFolder.RegisterTaskDefinition("PrinterClientTask", taskDefinition);
            //    log.Info("Task created successfully.");
            //}
        }
        catch (Exception ex)
        {
            log.Error("PrinterClientTask", ex);
        }
    }
}
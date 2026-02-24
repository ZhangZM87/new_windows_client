namespace PrinterService
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.PrinterServiceInstaller1 = new System.ServiceProcess.ServiceProcessInstaller();
            this.PrinterService = new System.ServiceProcess.ServiceInstaller();
            // 
            // PrinterServiceInstaller1
            // 
            this.PrinterServiceInstaller1.Account = System.ServiceProcess.ServiceAccount.LocalSystem;
            this.PrinterServiceInstaller1.Password = null;
            this.PrinterServiceInstaller1.Username = null;
            this.PrinterServiceInstaller1.AfterInstall += new System.Configuration.Install.InstallEventHandler(this.PrinterServiceInstaller1_AfterInstall);
            // 
            // PrinterService
            // 
            this.PrinterService.DelayedAutoStart = true;
            this.PrinterService.Description = "无人打印自助服务";
            this.PrinterService.ServiceName = "PrinterService";
            this.PrinterService.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
            this.PrinterService.AfterInstall += new System.Configuration.Install.InstallEventHandler(this.serviceInstaller1_AfterInstall);
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.PrinterServiceInstaller1,
            this.PrinterService});

        }

        #endregion
        private System.ServiceProcess.ServiceInstaller PrinterService;
        private System.ServiceProcess.ServiceProcessInstaller PrinterServiceInstaller1;
    }
}
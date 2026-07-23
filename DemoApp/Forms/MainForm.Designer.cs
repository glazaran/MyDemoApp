namespace DemoApp.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnActivityTypeForm = new DevExpress.XtraBars.BarButtonItem();
            this.btnCustomerTypeForm = new DevExpress.XtraBars.BarButtonItem();
            this.btnCustomersForm = new DevExpress.XtraBars.BarButtonItem();
            this.btnActivitiesForm = new DevExpress.XtraBars.BarButtonItem();
            this.btnPivotGridForm = new DevExpress.XtraBars.BarButtonItem();
            this.Main = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.xtraTabbedMdiManager1 = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.btnActivityTypeForm,
            this.btnCustomerTypeForm,
            this.btnCustomersForm,
            this.btnActivitiesForm,
            this.btnPivotGridForm});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 6;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.Main});
            this.ribbon.Size = new System.Drawing.Size(592, 158);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // btnActivityTypeForm
            // 
            this.btnActivityTypeForm.Caption = "Activity Type";
            this.btnActivityTypeForm.Id = 1;
            this.btnActivityTypeForm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnActivityTypeForm.ImageOptions.Image")));
            this.btnActivityTypeForm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnActivityTypeForm.ImageOptions.LargeImage")));
            this.btnActivityTypeForm.Name = "btnActivityTypeForm";
            this.btnActivityTypeForm.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem1_ItemClick);
            // 
            // btnCustomerTypeForm
            // 
            this.btnCustomerTypeForm.Caption = "Customer Type";
            this.btnCustomerTypeForm.Id = 2;
            this.btnCustomerTypeForm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomerTypeForm.ImageOptions.Image")));
            this.btnCustomerTypeForm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnCustomerTypeForm.ImageOptions.LargeImage")));
            this.btnCustomerTypeForm.Name = "btnCustomerTypeForm";
            // 
            // btnCustomersForm
            // 
            this.btnCustomersForm.Caption = "Customers";
            this.btnCustomersForm.Id = 3;
            this.btnCustomersForm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomersForm.ImageOptions.Image")));
            this.btnCustomersForm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnCustomersForm.ImageOptions.LargeImage")));
            this.btnCustomersForm.Name = "btnCustomersForm";
            this.btnCustomersForm.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem1_ItemClick_1);
            // 
            // btnActivitiesForm
            // 
            this.btnActivitiesForm.Caption = "Activities";
            this.btnActivitiesForm.Id = 4;
            this.btnActivitiesForm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnActivitiesForm.ImageOptions.Image")));
            this.btnActivitiesForm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnActivitiesForm.ImageOptions.LargeImage")));
            this.btnActivitiesForm.Name = "btnActivitiesForm";
            // 
            // btnPivotGridForm
            // 
            this.btnPivotGridForm.Caption = "Pivot Grid";
            this.btnPivotGridForm.Id = 5;
            this.btnPivotGridForm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnPivotGridForm.ImageOptions.Image")));
            this.btnPivotGridForm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnPivotGridForm.ImageOptions.LargeImage")));
            this.btnPivotGridForm.Name = "btnPivotGridForm";
            // 
            // Main
            // 
            this.Main.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.ribbonPageGroup2,
            this.ribbonPageGroup3});
            this.Main.Name = "Main";
            this.Main.Text = "Main";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.btnActivityTypeForm);
            this.ribbonPageGroup1.ItemLinks.Add(this.btnCustomerTypeForm);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "Type Setup";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.ItemLinks.Add(this.btnCustomersForm);
            this.ribbonPageGroup2.ItemLinks.Add(this.btnActivitiesForm);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            this.ribbonPageGroup2.Text = "View";
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.ItemLinks.Add(this.btnPivotGridForm);
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            this.ribbonPageGroup3.Text = "Analysis";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 559);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(592, 24);
            // 
            // xtraTabbedMdiManager1
            // 
            this.xtraTabbedMdiManager1.MdiParent = this;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 583);
            this.Controls.Add(this.ribbon);
            this.Controls.Add(this.ribbonStatusBar);
            this.IsMdiContainer = true;
            this.Name = "MainForm";
            this.Ribbon = this.ribbon;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage Main;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager1;
        private DevExpress.XtraBars.BarButtonItem btnActivityTypeForm;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarButtonItem btnCustomerTypeForm;
        private DevExpress.XtraBars.BarButtonItem btnCustomersForm;
        private DevExpress.XtraBars.BarButtonItem btnActivitiesForm;
        private DevExpress.XtraBars.BarButtonItem btnPivotGridForm;
    }
}
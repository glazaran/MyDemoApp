using DemoApp.BAL.Models;
using DemoApp.DAL.Entities;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoApp.Forms
{
    public partial class ActivityTypeGridForm : Form
    {
        public ActivityTypeGridForm()
        {
            InitializeComponent();
        }
        private List<ActivityTypeModel> _deletedActivityTypes = new List<ActivityTypeModel>();
        bool hasChanges;

        #region Methods
        private bool SaveData()
        {
            gridView1.CloseEditor();
            gridView1.UpdateCurrentRow();
            bsActivityType.EndEdit();

            var data = bsActivityType.DataSource as List<ActivityTypeModel>;

            using (var repository = new ActivityTypeRepository())
            {
                var result = repository.TrySave(data, _deletedActivityTypes);
                if (result.Success)
                {
                    _deletedActivityTypes.Clear();
                    return true;
                }
                else
                {
                    XtraMessageBox.Show($"Save Failed\r\n{result.Error}");
                    return false;
                }

            }
        }
        private void LoadData()
        {
            _deletedActivityTypes.Clear();
            using (var repository = new ActivityTypeRepository())
            {
                bsActivityType.DataSource = repository.GetActivityTypes();
            }
            hasChanges = false;
        }
        private void RefreshData()
        {
            if (hasChanges == true)
            {
                var result = XtraMessageBox.Show("You have unsaved changes. Wish to save before refresh?", "Refresh Message", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Cancel)
                {
                    return;
                }
                if (result == DialogResult.Yes)
                {
                    if (!SaveData())
                    {
                        return;
                    }
                }
            }
            LoadData();
        }

        private void barButtonSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveData();
            LoadData();
        }

        private void barButtonRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridView1.CloseEditor();
            gridView1.UpdateCurrentRow();
            bsActivityType.EndEdit();
            RefreshData();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void gridView1_EmbeddedNavigator_ButtonClick(object sender, NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType == NavigatorButtonType.Remove)
            {
                var record = gridView1.GetFocusedRow() as ActivityTypeModel;
                if (record != null & record.Id != Guid.Empty)
                {
                    _deletedActivityTypes.Add(record);
                    hasChanges = true;
                }
            }
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            hasChanges = true;
        }
    }
}

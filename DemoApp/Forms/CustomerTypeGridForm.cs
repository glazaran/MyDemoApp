using DemoApp.BAL.Models;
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
    public partial class CustomerTypeGridForm : Form
    {
        public CustomerTypeGridForm()
        {
            InitializeComponent();
        }
        private List<CustomerTypeModel> _deletedCustomerTypes = new List<CustomerTypeModel>();
        bool hasChanges;

        private bool SaveData()
        {
            gridView1.CloseEditor();
            gridView1.UpdateCurrentRow();
            bsCustomerTypes.EndEdit();

            var data = bsCustomerTypes.DataSource as List<CustomerTypeModel>;

            using (var repository = new CustomerTypeRepository())
            {
                var result = repository.TrySave(data, _deletedCustomerTypes);
                if (result.Success)
                {
                    _deletedCustomerTypes.Clear();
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
            _deletedCustomerTypes.Clear();
            using (var repository = new CustomerTypeRepository())
            {
                bsCustomerTypes.DataSource = repository.GetCustomerTypes();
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

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void CustomerTypeGridForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void gridControl1_EmbeddedNavigator_ButtonClick(object sender, DevExpress.XtraEditors.NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType == NavigatorButtonType.Remove)
            {
                var record = gridView1.GetFocusedRow() as CustomerTypeModel;
                if (record != null && record.Id != Guid.Empty)
                {
                    _deletedCustomerTypes.Add(record);
                    hasChanges = true;
                }
            }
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
            bsCustomerTypes.EndEdit();
            RefreshData();
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            hasChanges = true;
        }

    }

}


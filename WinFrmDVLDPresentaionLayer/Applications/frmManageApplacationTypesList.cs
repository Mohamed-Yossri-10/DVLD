using clsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFrmDVLDPresentaionLayer.Applications
{
    public partial class frmManageApplacationTypesList : Form
    {
        public frmManageApplacationTypesList()
        {
            InitializeComponent();
            dgvManageTestTypes.DataSource = clsAppTypes.GetAllApplacationTypes();
            DrowingDGV();
        }
   
           private void DrowingDGV()
        {
            // جعل الأعمدة تملأ عرض الجدول بالكامل
            dgvManageTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ضبط ارتفاع الصفوف
            dgvManageTestTypes.RowTemplate.Height = 35;

            // ضبط ارتفاع عناوين الأعمدة
            dgvManageTestTypes.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvManageTestTypes.ColumnHeadersHeight = 45;

            // ضبط حجم الخط داخل الجدول
            dgvManageTestTypes.DefaultCellStyle.Font = new Font("Segoe UI", 11);

            // ضبط حجم وخط عناوين الأعمدة
            dgvManageTestTypes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            // جعل الجدول يملأ المساحة المتاحة
           
        }
    }
    }


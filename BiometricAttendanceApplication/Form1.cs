using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GeneralSettingBL;
using GeneralSettingBO;
using HrisBL;
using HrisBO;
namespace BiometricAttendanceApplication
{
    public partial class frmBioMatericDevice : Form
    {
        DataTable dtAttendace = new DataTable();
        List<UserInfo> gUserInfo = new List<UserInfo>();
        public frmBioMatericDevice()
        {
            InitializeComponent();
            dtAttendace.Columns.Add("MachineNumber",typeof(int));
            dtAttendace.Columns.Add("IndRegID", typeof(int));
            dtAttendace.Columns.Add("DateTimeRecord", typeof(DateTime));
            dtAttendace.Columns.Add("DateOnlyRecord", typeof(DateTime));
            dtAttendace.Columns.Add("TimeOnlyRecord", typeof(DateTime));
            dtAttendace.Columns.Add("IpAddress", typeof(string));
            txtIPAddress.Text      = "192.168.10.201";
            txtIPAddressTwo.Text   = "192.168.10.109";
            txtIPAddressThree.Text = "192.168.10.205";
            txtIPAddressFour.Text  = "192.168.10.203";
            txtIpAddressFive.Text= "192.168.10.206";
            txtMachineNo.Text = "1";
        }

        private void btnConnectDevice_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = "192.168.18.202";
            string port = "4370";

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);
            if (isDeviceConnected)
            {
                MessageBox.Show("Device Connected Successfully");
            }
           

        }
        private void RaiseDeviceEvent(object sender, string actionType)
        {
            switch (actionType)
            {
                //case UniversalStatic.acx_Disconnect:
                //    {
                //        //ShowStatusBar("The device is switched off", true);
                //       // DisplayEmpty();
                //       // btnConnect.Text = "Connect";
                //       // ToggleControls(false);
                //        break;
                //    }

                default:
                    break;
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnGetData_Click(object sender, EventArgs e)
        {
            if(txtIPAddress.Text=="")
            {
                MessageBox.Show("Please enter IP Address");
                return;
            }
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddress.Text;
        
            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
            var bindingList = new BindingList<MachineInfo>(lstMachineInfo.ToList());
            //foreach (object o in lstMachineInfo)
            //{

            //}
            //  dtAttendace = new DataTable();
            dtAttendace.Clear();
            for (int i = 0; i < bindingList.Count; i++)
              {
                if (Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()).ToShortDateString() == dtAttendanceDatePicker.Value.ToShortDateString())
                    {
                    dtAttendace.Rows.Add(
                       Convert.ToInt32(bindingList[i].MachineNumber.ToString()),
                       Convert.ToInt32(bindingList[i].IndRegID.ToString()),
                       Convert.ToDateTime(bindingList[i].DateTimeRecord.ToString()),
                       Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()),
                       Convert.ToDateTime(bindingList[i].TimeOnlyRecord.ToString()),
                                  txtIPAddress.Text
                        );
                }
                //  MessageBox.Show(
                 //     Convert.ToInt32(bindingList[i].MachineNumber.ToString()));
              }
            //DataTable dt = ConvertListToDataTable(bindingList);
            //DataTable dt =  ToDataTable(lstMachineInfo);
            dgdData.DataSource = dtAttendace;
        }
        public DataTable ConvertListToDataTable(List<string[]> list)
        {
            // New table.
            DataTable table = new DataTable();

            // Get max columns.
            int columns = 0;
            foreach (var array in list)
            {
                if (array.Length > columns)
                {
                    columns = array.Length;
                }
            }

            // Add columns.
            for (int i = 0; i < columns; i++)
            {
                table.Columns.Add();
            }

            // Add rows.
            foreach (var array in list)
            {
                table.Rows.Add(array);
            }

            return table;
        }
        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
        private void btnSaveData_Click(object sender, EventArgs e)
        {
           // dtAttendace = new DataTable();
            dgdData.DataSource = dtAttendace;
            DeviceAttendanceBL objDeviceAttendanceBL = new DeviceAttendanceBL();
           int i= objDeviceAttendanceBL.SaveDeviceAttendance(dtAttendace);
            MessageBox.Show("Data Uploaded Successfully");
        }


        private void btnClearData_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddress.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);
            manipulator.ClearGLog(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
 //           ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));

        }

        private void btnUserData_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddress.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(txtMachineNo.Text.Trim()));
            gUserInfo = lstFingerPrintTemplates.ToList();
            dgdData.DataSource = lstFingerPrintTemplates;
        }

        private void btnUploadUserData_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulatora = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = "192.168.10.203";
            int iMachineNumber = 4;
            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);
            objZkeeper.EnableDevice(iMachineNumber, false);
           
            bool sStatus= manipulatora.UploadFTPTemplate(objZkeeper, 2, gUserInfo);
            objZkeeper.RefreshData(iMachineNumber);//the data in the device should be refreshed
            objZkeeper.EnableDevice(iMachineNumber, true);
            objZkeeper.BatchUpdate(iMachineNumber);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtIPAddressTwo.Text == "")
            {
                MessageBox.Show("Please enter IP Address");
                return;
            }
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressTwo.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
            var bindingList = new BindingList<MachineInfo>(lstMachineInfo.ToList());
            //foreach (object o in lstMachineInfo)
            //{

            //}
            //dtAttendace = new DataTable();
            dtAttendace.Clear();
            for (int i = 0; i < bindingList.Count; i++)
            {
                if (Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()).ToShortDateString() == dtAttendanceDatePicker.Value.ToShortDateString())
                {
                    dtAttendace.Rows.Add(
                   Convert.ToInt32(bindingList[i].MachineNumber.ToString()),
                   Convert.ToInt32(bindingList[i].IndRegID.ToString()),
                   Convert.ToDateTime(bindingList[i].DateTimeRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].TimeOnlyRecord.ToString()),
                    txtIPAddressTwo.Text

                    );
                }
                //  MessageBox.Show(
                //     Convert.ToInt32(bindingList[i].MachineNumber.ToString()));
            }
            //DataTable dt = ConvertListToDataTable(bindingList);
            //DataTable dt =  ToDataTable(lstMachineInfo);
            dgdData.DataSource = dtAttendace;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtIPAddressFour.Text == "")
            {
                MessageBox.Show("Please enter IP Address");
                return;
            }
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressFour.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
            var bindingList = new BindingList<MachineInfo>(lstMachineInfo.ToList());
            //foreach (object o in lstMachineInfo)
            //{

            //}
            //dtAttendace = new DataTable();
            dtAttendace.Clear();
            for (int i = 0; i < bindingList.Count; i++)
            {
                if (Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()).ToShortDateString() == dtAttendanceDatePicker.Value.ToShortDateString())
                {
                    dtAttendace.Rows.Add(
                   Convert.ToInt32(bindingList[i].MachineNumber.ToString()),
                   Convert.ToInt32(bindingList[i].IndRegID.ToString()),
                   Convert.ToDateTime(bindingList[i].DateTimeRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].TimeOnlyRecord.ToString()),
                    txtIPAddressFour.Text

                    );
                }
                //  MessageBox.Show(
                //     Convert.ToInt32(bindingList[i].MachineNumber.ToString()));
            }
            //DataTable dt = ConvertListToDataTable(bindingList);
            //DataTable dt =  ToDataTable(lstMachineInfo);
            dgdData.DataSource = dtAttendace;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtIPAddressThree.Text == "")
            {
                MessageBox.Show("Please enter IP Address");
                return;
            }
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressThree.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
            var bindingList = new BindingList<MachineInfo>(lstMachineInfo.ToList());
            //foreach (object o in lstMachineInfo)
            //{

            //}
            //dtAttendace = new DataTable();
            dtAttendace.Clear();
            for (int i = 0; i < bindingList.Count; i++)
            {
                if (Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()).ToShortDateString() == dtAttendanceDatePicker.Value.ToShortDateString())
                {
                    dtAttendace.Rows.Add(
                   Convert.ToInt32(bindingList[i].MachineNumber.ToString()),
                   Convert.ToInt32(bindingList[i].IndRegID.ToString()),
                   Convert.ToDateTime(bindingList[i].DateTimeRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].TimeOnlyRecord.ToString()),
                    txtIPAddressThree.Text

                    );
                }
                //  MessageBox.Show(
                //     Convert.ToInt32(bindingList[i].MachineNumber.ToString()));
            }
            //DataTable dt = ConvertListToDataTable(bindingList);
            //DataTable dt =  ToDataTable(lstMachineInfo);
            dgdData.DataSource = dtAttendace;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressTwo.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(txtMachineNo.Text.Trim()));
            gUserInfo = lstFingerPrintTemplates.ToList();
            dgdData.DataSource = lstFingerPrintTemplates;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressThree.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(txtMachineNo.Text.Trim()));
            gUserInfo = lstFingerPrintTemplates.ToList();
            dgdData.DataSource = lstFingerPrintTemplates;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIPAddressFour.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(txtMachineNo.Text.Trim()));
            gUserInfo = lstFingerPrintTemplates.ToList();
            dgdData.DataSource = lstFingerPrintTemplates;

        }
        private void copyAlltoClipboard()
        {
            dgdData.SelectAll();
            DataObject dataObj = dgdData.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            copyAlltoClipboard();
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Microsoft.Office.Interop.Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            Microsoft.Office.Interop.Excel.Range CR = (Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Cells[1, 1];
            CR.Select();
            xlWorkSheet.PasteSpecial(CR, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true);
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (txtIpAddressFive.Text == "")
            {
                MessageBox.Show("Please enter IP Address");
                return;
            }
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = txtIpAddressFive.Text; //txtIPAddressFour.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, Convert.ToInt32(txtMachineNo.Text));
            var bindingList = new BindingList<MachineInfo>(lstMachineInfo.ToList());
            //foreach (object o in lstMachineInfo)
            //{

            //}
            //dtAttendace = new DataTable();
            dtAttendace.Clear();
            for (int i = 0; i < bindingList.Count; i++)
            {
                if (Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()).ToShortDateString() == dtAttendanceDatePicker.Value.ToShortDateString())
                {
                    dtAttendace.Rows.Add(
                   Convert.ToInt32(bindingList[i].MachineNumber.ToString()),
                   Convert.ToInt32(bindingList[i].IndRegID.ToString()),
                   Convert.ToDateTime(bindingList[i].DateTimeRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].DateOnlyRecord.ToString()),
                   Convert.ToDateTime(bindingList[i].TimeOnlyRecord.ToString()),
                    txtIPAddressFour.Text

                    );
                }
                //  MessageBox.Show(
                //     Convert.ToInt32(bindingList[i].MachineNumber.ToString()));
            }
            //DataTable dt = ConvertListToDataTable(bindingList);
            //DataTable dt =  ToDataTable(lstMachineInfo);
            dgdData.DataSource = dtAttendace;

        }

        private void frmBioMatericDevice_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress =txtIpAddressFive.Text;

            int portNumber = 4370;
            objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

            ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(txtMachineNo.Text.Trim()));
            gUserInfo = lstFingerPrintTemplates.ToList();
            dgdData.DataSource = lstFingerPrintTemplates;

        }

        private void btnProcessAttendance_Click(object sender, EventArgs e)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.AttendanceDate = dtAttendanceDatePicker.Value;
            objEmployeeAttendanceBO.CreatedBy = 1;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = 1;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.FactoryId = 1;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.ProcessEmployeeAttendanceByFactoryId(objEmployeeAttendanceBO);
            if (iStatus == 1)
            {
                MessageBox.Show("Attendance Process Successfully");
            }
            else
            {
                MessageBox.Show("Process Error");
            }
        }

        private void btnProcessAttendanceRawing_Click(object sender, EventArgs e)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.AttendanceDate = dtAttendanceDatePicker.Value;
            objEmployeeAttendanceBO.CreatedBy = 1;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = 1;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.FactoryId = 2;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.ProcessEmployeeAttendanceByFactoryId(objEmployeeAttendanceBO);
            if (iStatus == 1)
            {
                MessageBox.Show("Attendance Process Successfully");
            }
            else
            {
                MessageBox.Show("Process Error");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.AttendanceDate = dtAttendanceDatePicker.Value;
            objEmployeeAttendanceBO.CreatedBy = 1;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = 1;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.FactoryId = 3;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.ProcessEmployeeAttendanceByFactoryId(objEmployeeAttendanceBO);
            if (iStatus == 1)
            {
                MessageBox.Show("Attendance Process Successfully");
            }
            else
            {
                MessageBox.Show("Process Error");
            }
        }
    }
}

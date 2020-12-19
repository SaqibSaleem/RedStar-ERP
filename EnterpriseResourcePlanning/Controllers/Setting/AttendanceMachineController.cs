using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GeneralSettingBL;
using GeneralSettingBO;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class AttendanceMachineController : Controller
    {
        // GET: AttendanceMachine
        public ActionResult Index()
        {
            DeviceManipulator manipulator = new DeviceManipulator();
            ZkemClient objZkeeper;
            bool isDeviceConnected;

            string ipAddress = "192.168.18.201";
            string port = "4370";
          
            int portNumber = 4370;
             objZkeeper = new ZkemClient(RaiseDeviceEvent);
            isDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);
            ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, 2);

            return View();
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
    }
}
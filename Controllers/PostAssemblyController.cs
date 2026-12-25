using BSLDaman.DAL;
using BSLDaman.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace BSLDaman.Controllers
{
    public class PostAssemblyController : ApiController
    {
        // GET: PostAssembly

        DALPostAssembly _DALPostAssembly = new DALPostAssembly();

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Insert_PostAssemblySinglePcsAssign")]
        public clsPostAssembly Fn_Insert_PostAssemblySinglePcsAssign(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            objResp = _DALPostAssembly.Fn_Insert_PostAssemblySinglePcsAssign(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Fetch_OperatorIDWisePostAssemOpNo")]
        public List<clsPostAssembly> Fn_Fetch_OperatorIDWisePostAssemOpNo(clsPostAssembly objReq)
        {
            var objResp = new List<clsPostAssembly>();
            objResp = _DALPostAssembly.Fn_Fetch_OperatorIDWisePostAssemOpNo(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Remove_PostAssemblyOpNoBySupervisor")]
        public clsPostAssembly Fn_Remove_PostAssemblyOpNoBySupervisor(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            objResp = _DALPostAssembly.Fn_Remove_PostAssemblyOpNoBySupervisor(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Check_PostAssemOpNoAlreadyAssign")]
        public clsPostAssembly Fn_Check_PostAssemOpNoAlreadyAssign(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            objResp = _DALPostAssembly.Fn_Check_PostAssemOpNoAlreadyAssign(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Fetch_PostAssemblyReport")]
        public List<clsPostAssemblyReport> Fn_Fetch_PostAssemblyReport(clsPostAssemblyReport objReq)
        {
            var objResp = new List<clsPostAssemblyReport>();
            objResp = _DALPostAssembly.Fn_Fetch_PostAssemblyReport(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Fetch_AllPostAssemOrderNumbers")]
        public List<clsPostAssemblyOrderList> Fn_Fetch_AllPostAssemOrderNumbers(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            objResp = _DALPostAssembly.Fn_Fetch_AllPostAssemOrderNumbers(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Fetch_OrderNumberWiseColor")]
        public List<clsPostAssemblyOrderList> Fn_Fetch_OrderNumberWiseColor(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            objResp = _DALPostAssembly.Fn_Fetch_OrderNumberWiseColor(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/PostAssembly/Fn_Fetch_OrderNumberWiseSize")]
        public List<clsPostAssemblyOrderList> Fn_Fetch_OrderNumberWiseSize(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            objResp = _DALPostAssembly.Fn_Fetch_OrderNumberWiseSize(objReq);
            return objResp;
        }


    }
}
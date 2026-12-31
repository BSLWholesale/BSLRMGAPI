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
    public class MOBFinishingQCController : ApiController
    {
        // GET: MOBFinishingQC
        //public ActionResult Index()
        //{
        //    return View();
        //}

        MOBDALFinishingQC _MOBDALFinishingQC = new MOBDALFinishingQC();

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Fetch_AllOrderNumbers")]
        public List<clsQCFinishingOrderList> Fn_Fetch_AllOrderNumbers(clsQCFinishingOrderList objReq)
        {
            var objResp = new List<clsQCFinishingOrderList>();
            objResp = _MOBDALFinishingQC.Fn_Fetch_AllOrderNumbers(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingCheckPoint")]
        public List<clsQCFinishingCheckPoint> Fn_Get_QC_FinishingCheckPoint(clsQCFinishingCheckPoint objReq)
        {
            var objResp = new List<clsQCFinishingCheckPoint>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingCheckPoint(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingDefects")]
        public List<clsQCFinishingDefects> Fn_Get_QC_FinishingDefects(clsQCFinishingDefects objReq)
        {
            var objResp = new List<clsQCFinishingDefects>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingDefects(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingOrderColor")]
        public List<clsQCFinishingColors> Fn_Get_QC_FinishingOrderColor(clsQCFinishingColors objReq)
        {
            var objResp = new List<clsQCFinishingColors>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingOrderColor(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingOrderSize")]
        public List<clsQCFinishingSize> Fn_Get_QC_FinishingOrderSize(clsQCFinishingSize objReq)
        {
            var objResp = new List<clsQCFinishingSize>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingOrderSize(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingOrderSubSection")]
        public List<clsQCFinishingSubSection> Fn_Get_QC_FinishingOrderSubSection(clsQCFinishingSubSection objReq)
        {
            var objResp = new List<clsQCFinishingSubSection>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingOrderSubSection(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Insert_QC_FinishingOrder_Defect")]
        public clsQCFinishingOrder Fn_Insert_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new clsQCFinishingOrder();
            objResp = _MOBDALFinishingQC.Fn_Insert_QC_FinishingOrder_Defect(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingOrder_Defect")]
        public List<clsQCFinishingOrder> Fn_Get_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new List<clsQCFinishingOrder>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingOrder_Defect(objReq);
            return objResp;
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Get_QC_FinishingOrder_DefectList")]
        public List<clsQCFinishingOrderDefectList> Fn_Get_QC_FinishingOrder_DefectList(clsQCFinishingOrderDefectList objReq)
        {
            var objResp = new List<clsQCFinishingOrderDefectList>();
            objResp = _MOBDALFinishingQC.Fn_Get_QC_FinishingOrder_DefectList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPut]
        [System.Web.Http.Route("api/MOBFinishingQC/Fn_Update_QC_FinishingOrder_Defect")]
        public clsQCFinishingOrder Fn_Update_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new clsQCFinishingOrder();
            objResp = _MOBDALFinishingQC.Fn_Update_QC_FinishingOrder_Defect(objReq);
            return objResp;
        }



    }
}
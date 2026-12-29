using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BSLDaman.Models
{
    public class clsFinishing
    {
    }

    public class clsQCFinishingCheckPoint
    {
        public string Products { get; set; }
        public string SubSection { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingDefects
    {
        public Int64 ID { get; set; }
        public string Products { get; set; }
        public string SubSection { get; set; }
        public string Defects { get; set; }
        public string ImageName { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingColors
    {
        public string OrderNo { get; set; }
        public string ColorName { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingSize
    {
        public string OrderNo { get; set; }
        public string ColorName { get; set; }
        public string SizeName { get; set; }
        public string SubSection { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingSubSection
    {
        public string OrderNo { get; set; }
        public string SubSection { get; set; }
        public String vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingOrder
    {
        public Int64 QCID { get; set; }
        public string OrderNo { get; set; }
        public string SizeName { get; set; }
        public string SubSection { get; set; }
        public Int64 Qty { get; set; }
        public string QCStatus { get; set; }
        public string PlyNo { get; set; }
        public string Opr { get; set; }
        public string DefectName { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
        public List<clsQCFinishingOrderDefectList> _oList { get; set; }
    }


    public class clsQCFinishingOrderList
    {
        public string OrderNo { get; set; }
        public string Product { get; set; }
        public Int64 Qty { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingOrderDefectList
    {
        public Int64 QCDetailID { get; set; }
        public Int64 QCID {  get; set; }
        public Int64 DefectID { get; set; }
        public string Defect { get; set; }
        public string ImageName { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }

    public class clsQCFinishingReport
    {
        public string OrderNo { get; set; }
        public string SizeName { get; set; }
        public Int64 OrderQty { get; set; }
        public string SubSection { get; set; }
        public string ColorName { get; set; }
        public string FTP { get; set; }
        public string Reject { get; set; }
        public string Repair { get; set; }
        public string Altered { get; set; }
        public string Pass { get; set; }
        public string SendRepair { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }


    public class clsQCFinishingDHUReport
    {
        public string StyleCode { get; set; }
        public string OrderNo { get; set; }
        public string SizeName { get; set; }
        public Int64 OrderQty { get; set; }
        public string SubSection { get; set; }
        public string ColorName { get; set; }
        public string FTP { get; set; }
        public string Reject { get; set; }
        public string Repair { get; set; }
        public string Altered { get; set; }
        public string Pass { get; set; }
        public string SendRepair { get; set; }
        public string SelectDate { get; set; }
        public string LineName { get; set; }
        public string Defectives { get; set; }
        public string TotalChecked { get; set; }
        public string FTPPercentage { get; set; }
        public string RejectPercentage { get; set; }
        public string TotalDefect { get; set; }
        public string DHUPercentage { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int vErrorCode { get; set; }
        public string vErrorMsg { get; set; }
    }


    public class clsQCUploadMeasurement
    {
        public int Id { get; set; }
        public string OrderNo { get; set; }
        public string MeasurementImage { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string vErrorMsg { get; set; }
        public int vErrorCode { get; set; }
    }






}
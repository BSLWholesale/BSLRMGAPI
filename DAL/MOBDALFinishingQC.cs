using BSLDaman.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;

namespace BSLDaman.DAL
{
    public class MOBDALFinishingQC
    {

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["BSL"].ConnectionString);
        DALOrder _DALOrder = new DALOrder();

        public List<clsQCFinishingOrderList> Fn_Fetch_AllOrderNumbers(clsQCFinishingOrderList objReq)
        {
            var objResp = new List<clsQCFinishingOrderList>();
            var obj = new clsQCFinishingOrderList();
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_MobileFinishingQC", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", "GetAllOrderNumbers");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingOrderList();
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
                        obj.Product = Convert.ToString(ds.Tables[0].Rows[i]["Product"]);
                        obj.Qty = Convert.ToInt64(ds.Tables[0].Rows[i]["Qty"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "Order Numbers records are not found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_AllOrderNumbers", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }



        public List<clsQCFinishingCheckPoint> Fn_Get_QC_FinishingCheckPoint(clsQCFinishingCheckPoint objReq)
        {
            var objResp = new List<clsQCFinishingCheckPoint>();
            var obj = new clsQCFinishingCheckPoint();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingCheckPoint");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DISTINCT Products, SubSection FROM QCFinishingCheckMaster WHERE 1=1";
                if (!String.IsNullOrWhiteSpace(objReq.Products))
                {
                    strSql = strSql + " AND Products = @Products";
                }
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    strSql = strSql + " AND SubSection = @SubSection";
                }
                strSql = strSql + " ORDER BY SubSection ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;
                if (!String.IsNullOrWhiteSpace(objReq.Products))
                {
                    cmd.Parameters.AddWithValue("@Products", objReq.Products);
                }
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    cmd.Parameters.AddWithValue("@SubSection", objReq.SubSection);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingCheckPoint();
                        obj.Products = Convert.ToString(ds.Tables[0].Rows[i]["Products"]);
                        obj.SubSection = Convert.ToString(ds.Tables[0].Rows[i]["SubSection"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingCheckPoint", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingCheckPoint");
            return objResp;
        }


        public List<clsQCFinishingDefects> Fn_Get_QC_FinishingDefects(clsQCFinishingDefects objReq)
        {
            var objResp = new List<clsQCFinishingDefects>();
            var obj = new clsQCFinishingDefects();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingDefects");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DISTINCT DefectsID, Products, SubSection, Defects, ImageName from  QACheckPointMaster WHERE 1=1";
                if (!String.IsNullOrWhiteSpace(objReq.Products))
                {
                    strSql = strSql + " AND Products = @Products";
                }
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    strSql = strSql + " AND SubSection = @SubSection";
                }
                strSql = strSql + " ORDER BY SubSection, Defects ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;
                if (!String.IsNullOrWhiteSpace(objReq.Products))
                {
                    cmd.Parameters.AddWithValue("@Products", objReq.Products);
                }
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    cmd.Parameters.AddWithValue("@SubSection", objReq.SubSection);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                string strImgPath = ConfigurationManager.AppSettings["GetFinishQCDefectImgPath"];
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingDefects();
                        obj.ID = Convert.ToInt64(ds.Tables[0].Rows[i]["DefectsID"]);
                        obj.Products = Convert.ToString(ds.Tables[0].Rows[i]["Products"]);
                        obj.SubSection = Convert.ToString(ds.Tables[0].Rows[i]["SubSection"]);
                        obj.Defects = Convert.ToString(ds.Tables[0].Rows[i]["Defects"]);
                        string strImageName = Convert.ToString(ds.Tables[0].Rows[i]["ImageName"]);
                        if (strImageName.Contains(","))
                        {
                            string[] parts = strImageName.Split(',');
                            string img = "";
                            foreach (var item in parts)
                            {
                                img += strImgPath + item + ",";
                            }
                            obj.ImageName = img.Substring(0, img.Length - 1);
                        }
                        else
                        {
                            obj.ImageName = strImgPath + Convert.ToString(ds.Tables[0].Rows[i]["ImageName"]);
                        }
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Records found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingDefects", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingDefects");
            return objResp;
        }


        public List<clsQCFinishingColors> Fn_Get_QC_FinishingOrderColor(clsQCFinishingColors objReq)
        {
            var objResp = new List<clsQCFinishingColors>();
            var obj = new clsQCFinishingColors();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingOrderColor");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DISTINCT ColorName, OrderNo FROM BundleCompile WHERE 1=1";
                if (!String.IsNullOrWhiteSpace(objReq.ColorName))
                {
                    strSql = strSql + " AND ColorName = @ColorName";
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    strSql = strSql + " AND OrderNo = @OrderNo ";
                }
                strSql = strSql + " ORDER BY ColorName ASC ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;
                if (!String.IsNullOrWhiteSpace(objReq.ColorName))
                {
                    cmd.Parameters.AddWithValue("@ColorName", objReq.ColorName);
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingColors();
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
                        obj.ColorName = Convert.ToString(ds.Tables[0].Rows[i]["ColorName"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Records found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingOrderColor", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingOrderColor");
            return objResp;
        }



        public List<clsQCFinishingSize> Fn_Get_QC_FinishingOrderSize(clsQCFinishingSize objReq)
        {
            var objResp = new List<clsQCFinishingSize>();
            var obj = new clsQCFinishingSize();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingOrderSize");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DISTINCT SizeName, ColorName, OrderNo FROM BundleCompile WHERE 1=1";
                if (!String.IsNullOrWhiteSpace(objReq.SizeName))
                {
                    strSql = strSql + " AND SizeName = @SizeName";
                }
                if (!String.IsNullOrWhiteSpace(objReq.ColorName))
                {
                    strSql = strSql + " AND ColorName = @ColorName";
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    strSql = strSql + " AND OrderNo = @OrderNo ";
                }
                strSql = strSql + " ORDER BY SizeName ASC ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;

                if (!String.IsNullOrWhiteSpace(objReq.SizeName))
                {
                    cmd.Parameters.AddWithValue("@SizeName", objReq.SizeName);
                }
                if (!String.IsNullOrWhiteSpace(objReq.ColorName))
                {
                    cmd.Parameters.AddWithValue("@ColorName", objReq.ColorName);
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingSize();
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
                        obj.ColorName = Convert.ToString(ds.Tables[0].Rows[i]["ColorName"]);
                        obj.SizeName = Convert.ToString(ds.Tables[0].Rows[i]["SizeName"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingOrderSize", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingOrderSize");
            return objResp;
        }


        public List<clsQCFinishingSubSection> Fn_Get_QC_FinishingOrderSubSection(clsQCFinishingSubSection objReq)
        {
            var objResp = new List<clsQCFinishingSubSection>();
            var obj = new clsQCFinishingSubSection();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingOrderSubSection");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DISTINCT SubSection, OrderNo FROM BundleCompile WHERE 1=1";
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    strSql = strSql + " AND SubSection = @SubSection";
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    strSql = strSql + " AND OrderNo = @OrderNo ";
                }
                strSql = strSql + " ORDER BY SubSection ASC ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;
                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    cmd.Parameters.AddWithValue("@SubSection", objReq.SubSection);
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingSubSection();
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
                        obj.SubSection = Convert.ToString(ds.Tables[0].Rows[i]["SubSection"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingOrderSubSection", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingOrderSubSection");
            return objResp;
        }


        public clsQCFinishingOrder Fn_Insert_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new clsQCFinishingOrder();
            var obj = new clsQCFinishingOrderDefectList();
            var objList = new List<clsQCFinishingOrderDefectList>();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Insert_QC_FinishingOrder_Defect");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                if (objReq.QCID == 0 || objReq.QCID == null)
                {
                    Int64 mxID = _DALOrder.Fn_Get_MXID("QC_FinishingOrder_CheckPoint", "QCID");
                    objReq.QCID = mxID;
                }

                if (String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Order No is Empty";
                }
                if (String.IsNullOrWhiteSpace(objReq.SizeName))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Size Name is Empty";
                }
                if (String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Sub Section is Empty";
                }
                if (String.IsNullOrWhiteSpace(objReq.QCStatus))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "QC Status is Empty";
                }
                if (objReq.Qty == 0)
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Qty is Zero";
                }
                if (objReq.CreatedBy == 0)
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Created By is Empty";
                }
                if (objReq.QCStatus != "FTP" && objReq._oList == null)
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "List is Empty";
                }
                if (objReq.PlyNo == "" || objReq.PlyNo == "0")
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Ply Number should not be empty or zero";
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("USP_MobileFinishingQC", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@QCID", objReq.QCID);
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                    cmd.Parameters.AddWithValue("@SizeName", objReq.SizeName);
                    cmd.Parameters.AddWithValue("@SubSection", objReq.SubSection);
                    cmd.Parameters.AddWithValue("@Qty", objReq.Qty);
                    cmd.Parameters.AddWithValue("@QCStatus", objReq.QCStatus);
                    cmd.Parameters.AddWithValue("@PlyNo", objReq.PlyNo);
                    cmd.Parameters.AddWithValue("@Opr", objReq.Opr);
                    cmd.Parameters.AddWithValue("@CreatedBy", objReq.CreatedBy);
                    cmd.Parameters.AddWithValue("@QueryType", "InsertQCFinishingOrder");

                    int i = 0;
                    i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        if (objReq.QCStatus == "FTP")
                        {

                        }
                        else
                        {
                            if (objReq._oList != null)
                            {
                                foreach (var oList in objReq._oList)
                                {
                                    #region upload Image

                                    if (!String.IsNullOrWhiteSpace(oList.ImageName))
                                    {
                                        string fileName = objReq.SubSection + "-" + Convert.ToString(objReq.QCID + "-" + oList.DefectID);
                                        string imgFile = oList.ImageName;

                                        byte[] imageBytes = Convert.FromBase64String(imgFile.Split(',')[1]);

                                        string filePath = HttpContext.Current.Server.MapPath(string.Format("~/Image/FinishQCDefectImage/{0}.jpg", fileName));
                                        System.IO.File.WriteAllBytes(filePath, imageBytes);
                                        oList.ImageName = fileName + ".jpg";

                                    }
                                    #endregion upload Image

                                    SqlCommand cmd1 = new SqlCommand("USP_MobileFinishingQC", Con);
                                    cmd1.CommandType = CommandType.StoredProcedure;

                                    cmd1.Parameters.AddWithValue("@QCID", objReq.QCID);
                                    cmd1.Parameters.AddWithValue("@DefectID", oList.DefectID);
                                    cmd1.Parameters.AddWithValue("@ImageName", oList.ImageName);
                                    cmd1.Parameters.AddWithValue("@CreatedBy", objReq.CreatedBy);
                                    cmd1.Parameters.AddWithValue("@QueryType", "InsertQCFinishingDefectList");
                                    int j = 0;
                                    j = cmd1.ExecuteNonQuery();
                                    if (j > 0)
                                    {
                                        obj = new clsQCFinishingOrderDefectList();
                                        obj.vErrorCode = 200;
                                        obj.vErrorMsg = "Success";
                                        objList.Add(obj);
                                    }
                                    else
                                    {
                                        obj.vErrorCode = 400;
                                        obj.vErrorMsg = "Error in Defect Insertion Time";
                                        objList.Add(obj);
                                    }
                                }
                                objResp._oList = objList;
                            }
                        }

                        objResp.QCID = objReq.QCID;
                        objResp.OrderNo = objReq.OrderNo;
                        objResp.SubSection = objReq.SubSection;
                        objResp.SizeName = objReq.SizeName;
                        objResp.Qty = objReq.Qty;
                        objResp.QCStatus = objReq.QCStatus;
                        objResp.PlyNo = objReq.PlyNo;
                        objResp.vErrorCode = 200;
                        objResp.vErrorMsg = "Success";
                    }
                    else
                    {
                        objResp.vErrorCode = 400;
                        objResp.vErrorMsg = "QC Finishing record insetion failed.";
                    }
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Insert_QC_FinishingOrder_Defect", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Insert_QC_FinishingOrder_Defect");
            return objResp;
        }



        public List<clsQCFinishingOrder> Fn_Get_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new List<clsQCFinishingOrder>();
            var obj = new clsQCFinishingOrder();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingOrder_Defect");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT QCID, OrderNo, SizeName, SubSection, Qty, QCStatus, PlyNo, Opr, CreatedBy,";
                strSql = strSql + "FORMAT(CreatedOn, 'dd-MMM-yyyy') AS CreatedOn FROM QC_FinishingOrder_CheckPoint WHERE 1=1";

                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    strSql = strSql + " AND SubSection = @SubSection";
                }
                if (!String.IsNullOrWhiteSpace(objReq.SizeName))
                {
                    strSql = strSql + " AND SizeName = @SizeName";
                }
                if (!String.IsNullOrWhiteSpace(objReq.QCStatus))
                {
                    strSql = strSql + " AND QCStatus = @QCStatus";
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    strSql = strSql + " AND OrderNo = @OrderNo ";
                }
                strSql = strSql + " ORDER BY QCID DESC";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;

                if (!String.IsNullOrWhiteSpace(objReq.SubSection))
                {
                    cmd.Parameters.AddWithValue("@SubSection", objReq.SubSection);
                }
                if (!String.IsNullOrWhiteSpace(objReq.SizeName))
                {
                    cmd.Parameters.AddWithValue("@SizeName", objReq.SizeName);
                }
                if (!String.IsNullOrWhiteSpace(objReq.QCStatus))
                {
                    cmd.Parameters.AddWithValue("@QCStatus", objReq.QCStatus);
                }
                if (!String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingOrder();
                        obj.QCID = Convert.ToInt64(ds.Tables[0].Rows[i]["QCID"]);
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
                        obj.SizeName = Convert.ToString(ds.Tables[0].Rows[i]["SizeName"]);
                        obj.SubSection = Convert.ToString(ds.Tables[0].Rows[i]["SubSection"]);
                        obj.Qty = Convert.ToInt64(ds.Tables[0].Rows[i]["Qty"]);
                        obj.QCStatus = Convert.ToString(ds.Tables[0].Rows[i]["QCStatus"]);
                        obj.PlyNo = Convert.ToString(ds.Tables[0].Rows[i]["PlyNo"]);
                        obj.Opr = Convert.ToString(ds.Tables[0].Rows[i]["Opr"]);
                        obj.CreatedBy = Convert.ToInt32(ds.Tables[0].Rows[i]["CreatedBy"]);
                        obj.CreatedOn = Convert.ToString(ds.Tables[0].Rows[i]["CreatedOn"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Records found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingOrder_Defect", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingOrder_Defect");
            return objResp;
        }



        public List<clsQCFinishingOrderDefectList> Fn_Get_QC_FinishingOrder_DefectList(clsQCFinishingOrderDefectList objReq)
        {
            var objResp = new List<clsQCFinishingOrderDefectList>();
            var obj = new clsQCFinishingOrderDefectList();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_QC_FinishingOrder_DefectList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT DL.QCDetailID, DL.QCID, DL.DefectID, CM.Defects, DL.ImageName,";
                strSql = strSql + " DL.CreatedBy, FORMAT(DL.CreatedOn, 'dd-MMM-yyyy') AS CreatedOn";
                strSql = strSql + " FROM QC_FinishingOrder_DefectList AS DL";
                strSql = strSql + " INNER JOIN QCFinishingCheckMaster AS CM";
                strSql = strSql + " ON DL.DefectID = CM.DefectsID WHERE 1=1";

                if (objReq.QCID != 0)
                {
                    strSql = strSql + " AND DL.QCID = @QCID";
                }

                strSql = strSql + " ORDER BY DL.QCID, CreatedOn ";

                SqlCommand cmd = new SqlCommand(strSql, Con);
                cmd.CommandType = CommandType.Text;

                if (objReq.QCID != 0)
                {
                    cmd.Parameters.AddWithValue("@QCID", objReq.QCID);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                string strImgPath = ConfigurationManager.AppSettings["UploadQCFinishDefectImgPath"];
                
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsQCFinishingOrderDefectList();
                        obj.QCDetailID = Convert.ToInt64(ds.Tables[0].Rows[i]["QCDetailID"]);
                        obj.QCID = Convert.ToInt64(ds.Tables[0].Rows[i]["QCID"]);
                        obj.DefectID = Convert.ToInt64(ds.Tables[0].Rows[i]["DefectID"]);
                        obj.Defect = Convert.ToString(ds.Tables[0].Rows[i]["Defects"]);
                        string strImageName = Convert.ToString(ds.Tables[0].Rows[i]["ImageName"]);
                        if (strImageName != "")
                        {
                            obj.ImageName = strImgPath + Convert.ToString(ds.Tables[0].Rows[i]["ImageName"]);
                        }
                        obj.CreatedBy = Convert.ToInt32(ds.Tables[0].Rows[i]["CreatedBy"]);
                        obj.CreatedOn = Convert.ToString(ds.Tables[0].Rows[i]["CreatedOn"]);
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Get_QC_FinishingOrder_DefectList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_QC_FinishingOrder_DefectList");
            return objResp;
        }


        public clsQCFinishingOrder Fn_Update_QC_FinishingOrder_Defect(clsQCFinishingOrder objReq)
        {
            var objResp = new clsQCFinishingOrder();
            var obj = new clsQCFinishingOrderDefectList();
            var objList = new List<clsQCFinishingOrderDefectList>();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Update_QC_FinishingOrder_Defect");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                if (objReq.QCID == 0 || objReq.QCID == null)
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "QC ID is Empty";
                }

                if (String.IsNullOrWhiteSpace(objReq.OrderNo))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Order No is Empty";
                }
                if (String.IsNullOrWhiteSpace(objReq.QCStatus))
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "QC Status is Empty";
                }

                if (objReq.ModifiedBy == 0)
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Modified By is Empty";
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("USP_MobileFinishingQC", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@QCID", objReq.QCID);
                    cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                    cmd.Parameters.AddWithValue("@QCStatus", objReq.QCStatus);
                    cmd.Parameters.AddWithValue("@ModifiedBy", objReq.ModifiedBy);
                    cmd.Parameters.AddWithValue("@QueryType", "UpdateQCFinishingOrder");

                    int i = 0;
                    i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        objResp.QCID = objReq.QCID;
                        objResp.OrderNo = objReq.OrderNo;
                        objResp.QCStatus = objReq.QCStatus;
                        objResp.vErrorCode = 200;
                        objResp.vErrorMsg = "Success";
                    }
                    else
                    {
                        objResp.vErrorCode = 400;
                        objResp.vErrorMsg = "QC Updating failed.";
                    }
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Update_QC_FinishingOrder_Defect", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Update_QC_FinishingOrder_Defect");
            return objResp;
        }



    }
}
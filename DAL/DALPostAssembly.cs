
using BSLDaman.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace BSLDaman.DAL
{
    public class DALPostAssembly
    {

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["BSL"].ConnectionString);

        public clsPostAssembly Fn_Insert_PostAssemblySinglePcsAssign(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Insert_PostAssemblySinglePcsAssign");
            var objCheck = new clsPostAssembly();
            objCheck.AppEmpID = objReq.AppEmpID;
            objCheck.OperationNo = objReq.OperationNo;
            objCheck.LineName = objReq.LineName;
            DALPostAssembly _DALPostAssembly = new DALPostAssembly();
            var objCheckResp = _DALPostAssembly.Fn_Check_PostAssemOpNoAlreadyAssign(objCheck);
            try
            {
                if (objCheckResp.vErrorCode == 200)
                {
                    objResp.vErrorMsg = objCheckResp.vErrorMsg;
                    objResp.vErrorCode = objCheckResp.vErrorCode;
                }
                else if (objReq.OperationNo == null || objReq.OperationNo == 0)
                {
                    objResp.vErrorMsg = "Please Select the Valid Operation Number";
                    objResp.vErrorCode = 300;
                }
                else if (objReq.AppEmpID == null || objReq.AppEmpID == 0)
                {
                    objResp.vErrorMsg = "Please Select the Valid Worker/Operator ID";
                    objResp.vErrorCode = 300;
                }
                else if (String.IsNullOrWhiteSpace(objReq.LineName))
                {
                    objResp.vErrorMsg = "Please Select the Valid Line Name";
                    objResp.vErrorCode = 300;
                }
                else
                {
                    if (Con.State == ConnectionState.Broken)
                    { Con.Close(); }
                    if (Con.State == ConnectionState.Closed)
                    { Con.Open(); }

                    SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OperationNo", objReq.OperationNo);
                    cmd.Parameters.AddWithValue("@AppEmpID", objReq.AppEmpID);
                    cmd.Parameters.AddWithValue("@LineName", objReq.LineName);
                    cmd.Parameters.AddWithValue("@SupervisorID", objReq.SupervisorID);
                    cmd.Parameters.AddWithValue("@QueryType", "InsertPostAssemblyOpNo");

                    int i = 0;
                    i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        objResp.vErrorCode = 200;
                        objResp.vErrorMsg = "Success";
                    }
                    else
                    {
                        objResp.vErrorCode = 400;
                        objResp.vErrorMsg = "Failed";
                    }
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Insert_PostAssemblySinglePcsAssign", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Insert_PostAssemblySinglePcsAssign");
            return objResp;
        }



        //public clsPostAssembly Fn_Insert_PostAssemblySinglePcsAssign(clsPostAssembly objReq)
        //{
        //    var objResp = new clsPostAssembly();
        //    Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Insert_PostAssemblySinglePcsAssign");
        //    try
        //    {
        //        if (objReq.OperationNo == null || objReq.OperationNo == 0)
        //        {
        //            objResp.vErrorMsg = "Please Select the Valid Operation Number";
        //            objResp.vErrorCode = 300;
        //        }
        //        else if (objReq.AppEmpID == null || objReq.AppEmpID == 0)
        //        {
        //            objResp.vErrorMsg = "Please Select the Valid Worker/Operator ID";
        //            objResp.vErrorCode = 300;
        //        }
        //        else if (String.IsNullOrWhiteSpace(objReq.LineName))
        //        {
        //            objResp.vErrorMsg = "Please Select the Valid Line Name";
        //            objResp.vErrorCode = 300;
        //        }

        //        else
        //        {
        //            // Split Multiple Line Names
        //            string[] arrLineNames = objReq.LineName
        //                .Split(',')
        //                .Select(x => x.Trim())
        //                .Where(x => !String.IsNullOrWhiteSpace(x))
        //                .Distinct(StringComparer.OrdinalIgnoreCase)
        //                .ToArray();

        //            if (arrLineNames.Length == 0)
        //            {
        //                objResp.vErrorMsg = "Please Select the Valid Line Name";
        //                objResp.vErrorCode = 300;
        //            }
        //            else
        //            {
        //                DALPostAssembly _DALPostAssembly = new DALPostAssembly();

        //                // Check Already Assigned Line Names
        //                foreach (string line in arrLineNames)
        //                {
        //                    var objCheck = new clsPostAssembly();

        //                    objCheck.AppEmpID = objReq.AppEmpID;
        //                    objCheck.OperationNo = objReq.OperationNo;
        //                    objCheck.LineName = line;

        //                    var objCheckResp = _DALPostAssembly.Fn_Check_PostAssemOpNoAlreadyAssign(objCheck);

        //                    if (objCheckResp.vErrorCode == 200)
        //                    {
        //                        objResp.vErrorMsg = objCheckResp.vErrorMsg;
        //                        objResp.vErrorCode = objCheckResp.vErrorCode;

        //                        return objResp;
        //                    }
        //                }

        //                if (Con.State == ConnectionState.Broken)
        //                { Con.Close(); }
        //                if (Con.State == ConnectionState.Closed)
        //                { Con.Open(); }

        //                int i = 0;

        //                // Insert Each Line Name Separately
        //                foreach (string line in arrLineNames)
        //                {
        //                    using (SqlCommand cmd = new SqlCommand("USP_MobilePostAssemblyApp", Con))
        //                    {
        //                        cmd.CommandType = CommandType.StoredProcedure;

        //                        cmd.Parameters.AddWithValue("@OperationNo", objReq.OperationNo);
        //                        cmd.Parameters.AddWithValue("@AppEmpID", objReq.AppEmpID);
        //                        cmd.Parameters.AddWithValue("@LineName", line);
        //                        cmd.Parameters.AddWithValue("@SupervisorID", objReq.SupervisorID);
        //                        cmd.Parameters.AddWithValue("@QueryType", "InsertPostAssemblyOpNo");

        //                        i = cmd.ExecuteNonQuery();
        //                    }
        //                }

        //                // Check Insertion Result
        //                if (i > 0)
        //                {
        //                    objResp.vErrorCode = 200;
        //                    objResp.vErrorMsg = "Success";
        //                }
        //                else
        //                {
        //                    objResp.vErrorCode = 400;
        //                    objResp.vErrorMsg = "Failed";
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        objResp.vErrorCode = 500;
        //        Logger.WriteLog("Function Name : Fn_Insert_PostAssemblySinglePcsAssign", " Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
        //        objResp.vErrorMsg = exp.Message.ToString();
        //    }
        //    finally
        //    {
        //        Con.Close();
        //    }
        //    Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Insert_PostAssemblySinglePcsAssign");
        //    return objResp;
        //}



        public List<clsPostAssembly> Fn_Fetch_OperatorIDWisePostAssemOpNo(clsPostAssembly objReq)
        {
            var objResp = new List<clsPostAssembly>();
            var obj = new clsPostAssembly();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_OperatorIDWisePostAssemOpNo");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppEmpID", objReq.AppEmpID);
                cmd.Parameters.AddWithValue("@QueryType", "FetchPostAssemblyOpNo");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsPostAssembly();
                        obj.PostAssemId = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"]);
                        obj.AppEmpID = Convert.ToInt32(ds.Tables[0].Rows[i]["AppEmpID"]);
                        obj.AppEmpName = Convert.ToString(ds.Tables[0].Rows[i]["AppEmpName"]);
                        obj.OperationNo = Convert.ToInt64(ds.Tables[0].Rows[i]["OperationNo"]);
                        obj.OperationName = Convert.ToString(ds.Tables[0].Rows[i]["Descriptions"]);
                        obj.LineName = Convert.ToString(ds.Tables[0].Rows[i]["LineName"]);
                        obj.SupervisorID = Convert.ToInt32(ds.Tables[0].Rows[i]["SupervisorID"]);
                        obj.SupervisorName = Convert.ToString(ds.Tables[0].Rows[i]["SupervisorName"]);
                        obj.SupervisorAssignedDate = Convert.ToString(ds.Tables[0].Rows[i]["SupAssignedDate"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "Post Assembly Op Numbers records are not found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_OperatorIDWisePostAssemOpNo", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_OperatorIDWisePostAssemOpNo");
            return objResp;
        }


        public clsPostAssembly Fn_Remove_PostAssemblyOpNoBySupervisor(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Remove_PostAssemblyOpNoBySupervisor");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", objReq.PostAssemId);
                cmd.Parameters.AddWithValue("@AppEmpID", objReq.AppEmpID);
                cmd.Parameters.AddWithValue("@OperationNo", objReq.OperationNo);
                cmd.Parameters.AddWithValue("@LineName", objReq.LineName);
                cmd.Parameters.AddWithValue("@SupervisorRemoveID", objReq.SupervisorRemoveID);
                cmd.Parameters.AddWithValue("@QueryType", "RemovePostAssemblyOpNumber");

                int i = 0;
                i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    objResp.vErrorMsg = "Success";
                    objResp.vErrorCode = 200;
                }
                else
                {
                    objResp.vErrorMsg = "Post Assembly Operation Numbers can not be remove";
                    objResp.vErrorCode = 404;
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Remove_PostAssemblyOpNoBySupervisor", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
                objResp.vErrorCode = 500;
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Remove_PostAssemblyOpNoBySupervisor");
            return objResp;
        }


        public clsPostAssembly Fn_Check_PostAssemOpNoAlreadyAssign(clsPostAssembly objReq)
        {
            var objResp = new clsPostAssembly();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Check_PostAssemOpNoAlreadyAssign");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppEmpID", objReq.AppEmpID);
                cmd.Parameters.AddWithValue("@OperationNo", objReq.OperationNo);
                cmd.Parameters.AddWithValue("@LineName", objReq.LineName);
                cmd.Parameters.AddWithValue("@QueryType", "CheckPostAssemOpNoAlreadyAssign");

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    objResp.vErrorMsg = "Post Assmebly Operation Number Already Assign for this line";
                    objResp.vErrorCode = 200;
                }
                else
                {
                    objResp.vErrorMsg = "Failed";
                    objResp.vErrorCode = 400;
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Check_PostAssemOpNoAlreadyAssign", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
                objResp.vErrorCode = 500;
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }


        //public List<clsPostAssemblyReport> Fn_Fetch_PostAssemblyReport(clsPostAssemblyReport objReq)
        //{
        //    var objResp = new List<clsPostAssemblyReport>();
        //    var obj = new clsPostAssemblyReport();
        //    Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_PostAssemblyReport");
        //    try
        //    {
        //        if (Con.State == ConnectionState.Broken)
        //        { Con.Close(); }
        //        if (Con.State == ConnectionState.Closed)
        //        { Con.Open(); }

        //        SqlCommand cmd = new SqlCommand("USP_PostAssemblyReport", Con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@FromDate", objReq.FromDate);
        //        cmd.Parameters.AddWithValue("@ToDate", objReq.ToDate);
        //        cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
        //        cmd.Parameters.AddWithValue("@OperationNo", objReq.OperationNo);
        //        cmd.Parameters.AddWithValue("@LineName", objReq.LineName);
        //        cmd.Parameters.AddWithValue("@ColorName", objReq.ColorName);
        //        cmd.Parameters.AddWithValue("@SizeName", objReq.SizeName);
        //        cmd.Parameters.AddWithValue("@BuyerCustomer", objReq.BuyerCustomer);
        //        cmd.Parameters.AddWithValue("@PageNumber", objReq.PageNumber);
        //        cmd.Parameters.AddWithValue("@PageSize", objReq.PageSize);
        //        cmd.Parameters.AddWithValue("@QueryType", "DateWisePostAssemReport");
        //        //if (objReq.ReportType == "DateWisePostAssemblyReport")
        //        //{
        //        //    cmd.Parameters.AddWithValue("@QueryType", "DateWisePostAssemReport");
        //        //}
        //        //if (objReq.ReportType == "SummaryWisePostAssemblyReport")
        //        //{
        //        //    cmd.Parameters.AddWithValue("@QueryType", "SummaryWisePostAssemReport");
        //        //}

        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        DataSet ds = new DataSet();
        //        da.Fill(ds);
        //        int i = 0;

        //        if (objReq.ReportType == "DateWisePostAssemblyReport")
        //        {
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                while (ds.Tables[0].Rows.Count > i)
        //                {
        //                    obj = new clsPostAssemblyReport();
        //                    obj.StyleCode = Convert.ToString(ds.Tables[0].Rows[i]["StyleCode"]);
        //                    obj.BuyerCustomer = Convert.ToString(ds.Tables[0].Rows[i]["BuyerName"]);
        //                    obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
        //                    obj.ColorName = Convert.ToString(ds.Tables[0].Rows[i]["ColorName"]);
        //                    obj.ScanDate = Convert.ToString(ds.Tables[0].Rows[i]["ScanDate"]);
        //                    obj.SizeName = Convert.ToString(ds.Tables[0].Rows[i]["SizeName"]);
        //                    obj.Qty = Convert.ToInt64(ds.Tables[0].Rows[i]["Qty"]);
        //                    obj.TotalQty = Convert.ToInt64(ds.Tables[0].Rows[i]["Total"]);

        //                    obj.vErrorCode = 200;
        //                    obj.vErrorMsg = "Success";
        //                    objResp.Add(obj);
        //                    i++;
        //                }
        //            }
        //            else
        //            {
        //                obj.vErrorCode = 404;
        //                obj.vErrorMsg = "No Date wise records found";
        //                objResp.Add(obj);
        //            }
        //        }
        //        else if (objReq.ReportType == "SummaryPostAssemblyReport")
        //        {
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                while (ds.Tables[0].Rows.Count > i)
        //                {
        //                    obj = new clsPostAssemblyReport();

        //                    obj.StyleCode = Convert.ToString(ds.Tables[0].Rows[i]["StyleCode"]);
        //                    obj.BuyerCustomer = Convert.ToString(ds.Tables[0].Rows[i]["BuyerName"]);
        //                    obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);
        //                    obj.ColorName = Convert.ToString(ds.Tables[0].Rows[i]["ColorName"]);
        //                    obj.ScanDate = Convert.ToString(ds.Tables[0].Rows[i]["ScanDate"]);
        //                    obj.SizeName = Convert.ToString(ds.Tables[0].Rows[i]["SizeName"]);
        //                    obj.Qty = Convert.ToInt64(ds.Tables[0].Rows[i]["Qty"]);
        //                    obj.TotalQty = Convert.ToInt64(ds.Tables[0].Rows[i]["Total"]);

        //                    obj.vErrorCode = 200;
        //                    obj.vErrorMsg = "Success";
        //                    objResp.Add(obj);
        //                    i++;
        //                }
        //            }
        //            else
        //            {
        //                obj.vErrorCode = 404;
        //                obj.vErrorMsg = "No Summary wise records found";
        //                objResp.Add(obj);
        //            }
        //        }
        //        else
        //        {

        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        obj.vErrorCode = 500;
        //        Logger.WriteLog("Function Name : Fn_Fetch_PostAssemblyReport", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace());
        //        obj.vErrorMsg = exp.Message.ToString();
        //        objResp.Add(obj);
        //    }
        //    finally
        //    {
        //        Con.Close();
        //    }
        //    Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_PostAssemblyReport");
        //    return objResp;
        //}


        public List<clsPostAssemblyReport> Fn_Fetch_PostAssemblyReport(clsPostAssemblyReport objReq)
        {
            var objResp = new List<clsPostAssemblyReport>();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_PostAssemblyReport");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                using (SqlCommand cmd = new SqlCommand("USP_PostAssemblyReport", Con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = (object)objReq.FromDate ?? DBNull.Value;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = (object)objReq.ToDate ?? DBNull.Value;
                    cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar, 50).Value = string.IsNullOrEmpty(objReq.OrderNo) ? (object)DBNull.Value : objReq.OrderNo;
                    cmd.Parameters.Add("@OperationNo", SqlDbType.Int).Value = objReq.OperationNo == 0 ? (object)DBNull.Value : objReq.OperationNo;
                    cmd.Parameters.Add("@LineName", SqlDbType.VarChar, 50).Value = string.IsNullOrEmpty(objReq.LineName) ? (object)DBNull.Value : objReq.LineName;
                    cmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = string.IsNullOrEmpty(objReq.ColorName) ? (object)DBNull.Value : objReq.ColorName;
                    cmd.Parameters.Add("@SizeName", SqlDbType.VarChar, 50).Value = string.IsNullOrEmpty(objReq.SizeName) ? (object)DBNull.Value : objReq.SizeName;
                    cmd.Parameters.Add("@BuyerCustomer", SqlDbType.VarChar, 100).Value = string.IsNullOrEmpty(objReq.BuyerCustomer) ? (object)DBNull.Value : objReq.BuyerCustomer;
                    cmd.Parameters.Add("@AppEmpID", SqlDbType.Int).Value = objReq.AppEmpID == 0 ? (object)DBNull.Value : objReq.AppEmpID;
                    cmd.Parameters.Add("@PageNumber", SqlDbType.Int).Value = objReq.PageNumber;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = objReq.PageSize;
                    cmd.Parameters.Add("@QueryType", SqlDbType.VarChar, 50).Value = "DateWisePostAssemReport";
                    cmd.Parameters.Add("@ExportAll", SqlDbType.Bit).Value = objReq.ExportAll;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            var noData = new clsPostAssemblyReport();
                            noData.vErrorCode = 404;
                            noData.vErrorMsg = "No records found";
                            objResp.Add(noData);
                            return objResp;
                        }

                        DataTable dt = ds.Tables[0];

                        // Check whether stored procedure returned a message
                        if (dt.Columns.Contains("Message"))
                        {
                            var noData = new clsPostAssemblyReport();
                            noData.vErrorCode = 404;
                            noData.vErrorMsg = Convert.ToString(dt.Rows[0]["Message"]);
                            objResp.Add(noData);
                            return objResp;
                        }

                        // Columns which are not size columns
                        var fixedColumns = new HashSet<string>(
                            StringComparer.OrdinalIgnoreCase)
                            {
                                "StyleCode",
                                "BuyerName",
                                "OrderNo",
                                "ColorName",
                                "AppEmpID",
                                "EmpName",
                                "ScanDate",
                                "TotalQty",
                                "TotalRows"
                            };

                        foreach (DataRow row in dt.Rows)
                        {
                            var obj = new clsPostAssemblyReport();

                            obj.StyleCode = Convert.ToString(row["StyleCode"]);
                            obj.BuyerCustomer = Convert.ToString(row["BuyerName"]);
                            obj.OrderNo = Convert.ToString(row["OrderNo"]);
                            obj.ColorName = Convert.ToString(row["ColorName"]);
                            obj.AppEmpID = Convert.ToInt32(row["AppEmpID"]);
                            obj.AppEmpName = Convert.ToString(row["EmpName"]);
                            obj.ScanDate = Convert.ToString(row["ScanDate"]);
                            obj.TotalQty = row["TotalQty"] == DBNull.Value ? 0 : Convert.ToInt64(row["TotalQty"]);
                            obj.TotalRows = row["TotalRows"] == DBNull.Value ? 0 : Convert.ToInt64(row["TotalRows"]);

                            // Read dynamic size columns
                            obj.SizeQuantities = new Dictionary<string, long>();

                            foreach (DataColumn column in dt.Columns)
                            {
                                if (!fixedColumns.Contains(column.ColumnName))
                                {
                                    obj.SizeQuantities[column.ColumnName] =
                                        row[column] == DBNull.Value ? 0 : Convert.ToInt64(row[column]);
                                }
                            }

                            obj.vErrorCode = 200;
                            obj.vErrorMsg = "Success";

                            objResp.Add(obj);
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                var obj = new clsPostAssemblyReport();
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_PostAssemblyReport", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace());
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_PostAssemblyReport");
            return objResp;
        }



        public List<clsPostAssemblyOrderList> Fn_Fetch_AllPostAssemOrderNumbers(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            var obj = new clsPostAssemblyOrderList();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_AllPostAssemOrderNumbers");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", "FetchAllOrderNoPostAssem");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsPostAssemblyOrderList();
                        obj.OrderNo = Convert.ToString(ds.Tables[0].Rows[i]["OrderNo"]);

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
                Logger.WriteLog("Function Name : Fn_Fetch_AllPostAssemOrderNumbers", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_AllPostAssemOrderNumbers");
            return objResp;
        }


        public List<clsPostAssemblyOrderList> Fn_Fetch_OrderNumberWiseColor(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            var obj = new clsPostAssemblyOrderList();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_OrderNumberWiseColor");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                cmd.Parameters.AddWithValue("@QueryType", "FetchOrderNoWiseColor");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsPostAssemblyOrderList();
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
                    obj.vErrorMsg = "Color Name are not found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_OrderNumberWiseColor", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_OrderNumberWiseColor");
            return objResp;
        }


        public List<clsPostAssemblyOrderList> Fn_Fetch_OrderNumberWiseSize(clsPostAssemblyOrderList objReq)
        {
            var objResp = new List<clsPostAssemblyOrderList>();
            var obj = new clsPostAssemblyOrderList();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_OrderNumberWiseSize");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_PostAssemblyWeb", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderNo", objReq.OrderNo);
                cmd.Parameters.AddWithValue("@QueryType", "FetchOrderNoWiseSizeName");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                int i = 0;

                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsPostAssemblyOrderList();
                        obj.SizeName = Convert.ToString(ds.Tables[0].Rows[i]["Size"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "Size Name are not found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_OrderNumberWiseSize", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_OrderNumberWiseSize");
            return objResp;
        }



    }
}
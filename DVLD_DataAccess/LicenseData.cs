using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Runtime;
using System.Net;
using System.Security.Policy;

namespace DVLD_DataAccess
{
    public static class clsLicenseData
    {

        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"			select InternationalLicenseID as [Int.License ID] , ApplicationID as [Application ID]
			,DriverID as [Driver ID] , IssuedUsingLocalLicenseID as [L.License ID] ,
			IssueDate as [Issue Date] , ExpirationDate as [Expiration Date] , IsActive as [Is Active]
			from InternationalLicenses";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        public static DataTable GetAllLicenseClasses()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from LicenseClasses";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static string GetLicenseClassNameByID(int LicenseClassID)
        {
            string LicenseClassName = "";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"Select * from LicenseClasses Where LicenseClassID = @LicenseClassID; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LicenseClassName = (string)reader["ClassName"];
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                LicenseClassName = "";
            }
            finally
            {
                connection.Close();

            }

            return LicenseClassName;
        }

        public static bool GetLicenseClassByID(int licenseClassID, ref string className, ref string classDescription, ref int minimumAllowedAge,
                ref int defaultValidityLength, ref decimal classFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from LicenseClasses where LicenseClassID = @licenseClassID ; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@licenseClassID", licenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    className = (string)reader["ClassName"];
                    classDescription = (string)reader["ClassDescription"];
                    minimumAllowedAge =  Convert.ToInt32(reader["MinimumAllowedAge"]);
                    defaultValidityLength = Convert.ToInt32(reader["DefaultValidityLength"]);
                    classFees = (decimal)reader["ClassFees"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool GetLicenseByApplicationID(ref int LicenseID ,int  ApplicationID , ref int DriverID , ref DateTime IssueDate , ref DateTime ExpirationDate , ref string Notes
            , ref decimal PaidFees , ref bool IsActive , ref int IssueReason , ref int CreatedByUserID , ref int LicenseClassID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Licenses where ApplicationID = @ApplicationID ; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LicenseID = (int)reader["LicenseID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];


                    if (reader["Notes"] == System.DBNull.Value)
                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];


                    PaidFees = (decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = Convert.ToInt32( reader["IssueReason"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];



                }
                else
                {

                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetLicenseByApplicationID(int LicenseID , ref int ApplicationID, ref int DriverID , ref int LicenseClassID , ref DateTime IssueDate ,
            ref DateTime ExpirationDate , ref string Notes, ref decimal PaidFees , ref bool IsActive , ref int IssueReason , ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Licenses where LicenseID = @LicenseID ; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];


                    if (reader["Notes"] == System.DBNull.Value)
                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];


                    PaidFees = (decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = Convert.ToInt32(reader["IssueReason"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static int AddNewLicense(int ApplicationID , int DriverID , int LicenseClass , DateTime IssueDate , DateTime ExpirationDate , string Notes 
            , decimal PaidFees , bool IsActive , int IssueReason , int CreatedByUserID )
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Licenses (ApplicationID , DriverID , LicenseClass , IssueDate , ExpirationDate , Notes 
							, PaidFees , IsActive , IssueReason , CreatedByUserID )
							Values (@ApplicationID , @DriverID , @LicenseClass , @IssueDate , @ExpirationDate , @Notes 
							, @PaidFees , @IsActive , @IssueReason , @CreatedByUserID) Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if(Notes != null && Notes != "")
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes" , System.DBNull.Value);    

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return LicenseID;
        }

        public static DataTable GetAllLocalLicensesByDriverID(int DriverID)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"			SELECT        Licenses.LicenseID AS [Lic ID], Licenses.ApplicationID AS [App ID], LicenseClasses.ClassName as [Class Name],
			IssueDate as [Issue Date] , ExpirationDate as [Expiration Date] , IsActive as [Is Active]
			FROM            Licenses INNER JOIN
			                         LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
			WHERE        (Licenses.DriverID = @DriverID) ;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID" , DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllInternationalLicensesByDriverID(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"
			select InternationalLicenseID as [Int.License ID] , ApplicationID as [Application ID] , IssuedUsingLocalLicenseID as [L.License ID] , IssueDate as [Issue Date]
			,ExpirationDate as [Expiration Date] , IsActive as [Is Active] from InternationalLicenses where DriverID = @DriverID ; 
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewInternationalLicense( int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate , DateTime ExpirationDate, bool IsActive 
            , int CreatedByUserID , int ApplicantPersonID)
        {
            int INLicense = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Applications (ApplicantPersonID , ApplicationDate , ApplicationTypeID , ApplicationStatus , LastStatusDate 
				, PaidFees , CreatedByUserID )
				Values (@ApplicantPersonID , GETDATE() , 6 , 3 , GETDATE() , 50 ,@CreatedByUserID )
				insert into   InternationalLicenses
				(ApplicationID , DriverID , IssuedUsingLocalLicenseID , IssueDate , ExpirationDate , IsActive , CreatedByUserID)
			Values (SCOPE_IDENTITY() , @DriverID , @IssuedUsingLocalLicenseID , @IssueDate , @ExpirationDate , @IsActive , @CreatedByUserID) 
			Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    INLicense = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return INLicense;
        }

        public static bool GetInternationalLicenseByLicenseID( int IssuedUsingLocalLicenseID, ref int InternationalLicenseID , ref int ApplicationID
                , ref DateTime IssueDate , ref DateTime ExpirationDate , ref bool IsActive , ref int CreatedByUserID , ref int LicenseClass )
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"SELECT        InternationalLicenses.InternationalLicenseID, InternationalLicenses.ApplicationID,
				InternationalLicenses.DriverID, InternationalLicenses.IssuedUsingLocalLicenseID, InternationalLicenses.IssueDate, 
                         InternationalLicenses.ExpirationDate, InternationalLicenses.IsActive, InternationalLicenses.CreatedByUserID
						  , Licenses.LicenseClass
                FROM            InternationalLicenses INNER JOIN
                                         Licenses ON InternationalLicenses.IssuedUsingLocalLicenseID = Licenses.LicenseID
                WHERE        (InternationalLicenses.IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID);";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    InternationalLicenseID = (int)reader["InternationalLicenseID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    LicenseClass = (int)reader["LicenseClass"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetInternationalLicenseByID(int InternationalLicenseID , ref int IssuedUsingLocalLicenseID, ref int ApplicationID
                , ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID, ref int LicenseClassID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"SELECT        InternationalLicenses.InternationalLicenseID, InternationalLicenses.ApplicationID,
				InternationalLicenses.DriverID, InternationalLicenses.IssuedUsingLocalLicenseID, InternationalLicenses.IssueDate, 
                         InternationalLicenses.ExpirationDate, InternationalLicenses.IsActive, InternationalLicenses.CreatedByUserID
						  , Licenses.LicenseClass
                FROM            InternationalLicenses INNER JOIN
                                         Licenses ON InternationalLicenses.IssuedUsingLocalLicenseID = Licenses.LicenseID
                WHERE        (InternationalLicenses.InternationalLicenseID = @InternationalLicenseID);";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    LicenseClassID = (int)reader["LicenseClass"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static int RenewLicense(int OldLicenseID  , int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes
            , decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID , int ApplicantPersonID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE  Licenses 
                        SET IsActive = 0
						 where LicenseID = @OldLicenseID  ; 
						
						insert into Applications (ApplicantPersonID , ApplicationDate, 
						ApplicationTypeID , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID)
						Values (@ApplicantPersonID , GETDATE() , 2 , 3 , GETDATE(), 5, @CreatedByUserID  )  
				 insert into Licenses (ApplicationID , DriverID , LicenseClass , IssueDate , ExpirationDate , Notes 
					, PaidFees , IsActive , IssueReason , CreatedByUserID )
					Values (SCOPE_IDENTITY() , @DriverID , @LicenseClass , @IssueDate , @ExpirationDate , @Notes 
					, @PaidFees , @IsActive , @IssueReason , @CreatedByUserID) Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@OldLicenseID", OldLicenseID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes != null && Notes != "")
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return LicenseID;
        }

        public static int ReplaceDamagedLicense(int OldLicenseID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes
            , decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID, int ApplicantPersonID)
        {

            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE  Licenses 
                        SET IsActive = 0
						 where LicenseID = @OldLicenseID  ; 
						
						insert into Applications (ApplicantPersonID , ApplicationDate, 
						ApplicationTypeID , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID)
						Values (@ApplicantPersonID , GETDATE() , 4 , 3 , GETDATE(), 5, @CreatedByUserID  )  
				 insert into Licenses (ApplicationID , DriverID , LicenseClass , IssueDate , ExpirationDate , Notes 
					, PaidFees , IsActive , IssueReason , CreatedByUserID )
					Values (SCOPE_IDENTITY() , @DriverID , @LicenseClass , @IssueDate , @ExpirationDate , @Notes 
					, @PaidFees , @IsActive , @IssueReason , @CreatedByUserID) Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@OldLicenseID", OldLicenseID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes != null && Notes != "")
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return LicenseID;
        }

        public static int ReplaceLostLicense(int OldLicenseID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes
            , decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID, int ApplicantPersonID)
        {

            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE  Licenses 
                        SET IsActive = 0
						 where LicenseID = @OldLicenseID  ; 
						
						insert into Applications (ApplicantPersonID , ApplicationDate, 
						ApplicationTypeID , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID)
						Values (@ApplicantPersonID , GETDATE() , 3 , 3 , GETDATE(), 10 , @CreatedByUserID  )  
				 insert into Licenses (ApplicationID , DriverID , LicenseClass , IssueDate , ExpirationDate , Notes 
					, PaidFees , IsActive , IssueReason , CreatedByUserID )
					Values (SCOPE_IDENTITY() , @DriverID , @LicenseClass , @IssueDate , @ExpirationDate , @Notes 
					, @PaidFees , @IsActive , @IssueReason , @CreatedByUserID) Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@OldLicenseID", OldLicenseID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes != null && Notes != "")
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return LicenseID;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = $@"SELECT    DetainID as [D.ID] , Licenses.LicenseID as [L.ID] , DetainDate as [D.Date] , IsReleased as [Is Released] 
                        , FineFees as [Fine Fees] , ReleaseDate as [Release Date] , NationalNo as [N.No],
                        FirstName + ' ' + SecondName + ' ' +ThirdName +' ' + LastName as [Full Name] , ReleaseApplicationID as [Release App.ID]
                        FROM            DetainedLicenses INNER JOIN
                         Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID INNER JOIN
                         Drivers ON Licenses.DriverID = Drivers.DriverID INNER JOIN
                         People ON Drivers.PersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;  
        }
        public static bool GetDetainedLicenseByLicenseID(int LicenseID , ref int DetainID , ref DateTime DetainDate , ref decimal FineFees , ref int CreatedByUserID
            , ref bool IsReleased
                , ref DateTime ReleaseDate , ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from DetainedLicenses where LicenseID = @LicenseID ; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (decimal)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == System.DBNull.Value )
                        ReleaseDate = DateTime.MinValue;
                    else 
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == System.DBNull.Value)
                        ReleasedByUserID = -1;
                    else
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == System.DBNull.Value)
                        ReleaseApplicationID = -1;
                    else
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetDetainedLicenseByID( int DetainID, ref int LicenseID , ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID
            , ref bool IsReleased
                , ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from DetainedLicenses where DetainID = @DetainID ; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (decimal)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == System.DBNull.Value)
                        ReleaseDate = DateTime.MinValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == System.DBNull.Value)
                        ReleasedByUserID = -1;
                    else
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == System.DBNull.Value)
                        ReleaseApplicationID = -1;
                    else
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];

                }
                else
                {

                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static int DetainLicense(int LicenseID , decimal FineFees , int CreatedByUserID)
        {
            int DetainID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into DetainedLicenses (LicenseID , DetainDate , FineFees , CreatedByUserID , IsReleased , 
						 ReleaseDate , ReleasedByUserID , ReleaseApplicationID)
						 values (@LicenseID , GETDATE() , @FineFees  , @CreatedByUserID , 0 , null , null , null) select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DetainID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return DetainID;
        }


        public static bool IsLicenseDetained(int LicenseID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select found = 1 from DetainedLicenses where LicenseID = @LicenseID and IsReleased = 0 ;  ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool ReleaseLicense(int LicenseID , int ApplicantPersonID , int CreatedByUserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Applications (ApplicantPersonID , ApplicationDate, 
						ApplicationTypeID , ApplicationStatus , LastStatusDate , PaidFees , CreatedByUserID)
						Values (@ApplicantPersonID , GETDATE() , 5 , 3 , GETDATE(), 15 , @CreatedByUserID);

						update DetainedLicenses 
						set IsReleased = 1 ,
						ReleaseDate = GETDATE(),
						ReleasedByUserID = @CreatedByUserID , 
						ReleaseApplicationID = SCOPE_IDENTITY()
						where LicenseID = @LicenseID ;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
    }
}


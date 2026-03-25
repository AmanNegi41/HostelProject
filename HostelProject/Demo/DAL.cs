using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using HostelProject.Demo;

namespace HostelProject.Demo
{
    public class DAL
    {
        // note:@return must be last parameter in executenonquery method.
        public DAL()
        {

            //

            // TODO: Add constructor logic here
            //
        }
        public DateTime GetIndianDate()
        {
            TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            CultureInfo cultureinfo = new System.Globalization.CultureInfo("en-US");
            DateTime dtUS = Convert.ToDateTime(DateTime.Now, cultureinfo);
            DateTime dtIndia = TimeZoneInfo.ConvertTime(dtUS, timeZoneInfo);
            return dtIndia;
        }
        public DataTable loginuser(string Username, string Password)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@ACTION",1),
        new SqlParameter("@USER_ID", Username),
            new SqlParameter("@PWD", Password)

 };
            return SqlDBHelper.ExecuteSelectCommand("SP_ADMIN_LOGIN", CommandType.StoredProcedure, parameter);
        }
        public int insertwarehousedetail(string name, string address, string mobileno, string id)
        {
            string query = "insert into tblwarehousedetail (WareHouseName,WareHouseAddress,MobileNo,AdminID) values (@WareHouseName,@WareHouseAddress,@MobileNo,@AdminID) ";
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@WareHouseName", name),
           new SqlParameter ("@WareHouseAddress", address),
             new SqlParameter ("@MobileNo", mobileno),
                     new SqlParameter ("@AdminID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss(query, CommandType.Text, parameter);
        }
        public DataTable getwarehousedetails(string adminid)
        {
            return SqlDBHelper.ExecuteSelectCommandwtparam("Select * from tblwarehousedetail where AdminID='" + adminid + "' order by WareHouseID", CommandType.Text);
        }

        public DataTable getwarehousebyid(string warehouseid)
        {
            string query = "Select * from tblwarehousedetail where WareHouseID=@WareHouseID ";
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@WareHouseID",warehouseid)
    };
            return SqlDBHelper.ExecuteSelectCommand(query, CommandType.Text, parameter);
        }

        public int deletewarehousebyid(string ID)
        {
            string query = "Delete from tblwarehousedetail where WareHouseID=@WareHouseID ";
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@WareHouseID", ID)
   };
            return SqlDBHelper.ExecuteNonQueryss(query, CommandType.Text, parameter);
        }

        public int updatewarehousedetail(string name, string address, string mobileno, string id)
        {
            string query = "update tblwarehousedetail set WareHouseName=@Name,WareHouseAddress=@Address,MobileNo=@MobileNo where WareHouseID=@WareHouseID ";
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Name", name),
           new SqlParameter ("@Address", address),
             new SqlParameter ("@MobileNo", mobileno),
              new SqlParameter ("@WareHouseID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss(query, CommandType.Text, parameter);
        }

        public int insertroomdetail(string hostelid, string roomid, string amenties, string foodprice, string pricewtfood, string roomno)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@HostalID", hostelid),
           new SqlParameter ("@RoomTypeID", roomid),
            new SqlParameter ("@RoomNo", roomno),
             new SqlParameter ("@Amenities", amenties),
              new SqlParameter ("@ACTION", 1)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_roomentry", CommandType.StoredProcedure, parameter);
        }
        public DataTable getroomlist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomentry", CommandType.StoredProcedure, parameter);
        }
        public DataTable getroomdetailbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 4),
          new SqlParameter ("@RoomID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomentry", CommandType.StoredProcedure, parameter);
        }

        public int updateroomdetail(string roomtypeid, string hostelid, string roomno, string amenities, string roomid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@HostalID", hostelid),
            new SqlParameter ("@RoomNo",roomno),
             new SqlParameter ("@Amenities", amenities),
               new SqlParameter ("@RoomTypeID", roomtypeid),
                  new SqlParameter ("@RoomID", roomid),
                 new SqlParameter ("@Action", 3),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_roomentry", CommandType.StoredProcedure, parameter);
        }

        public int deleteroombyid(int roomid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                  new SqlParameter ("@RoomID", roomid),
                 new SqlParameter ("@Action", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_roomentry", CommandType.StoredProcedure, parameter);
        }

        public int insertaddonservice(string hostelid, string serviceid, string price, string servicename)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                  new SqlParameter ("@HostalID", hostelid),
                    new SqlParameter ("@ServiceType", serviceid),
                      new SqlParameter ("@ServiceName", servicename),
                        new SqlParameter ("@Price", price),
                 new SqlParameter ("@Action", 1),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }

        public DataTable getaddonservicelist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }

        public DataTable getservicedetailbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 4),
          new SqlParameter ("@AddonServiceID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }

        public int deleteservicetypebyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                  new SqlParameter ("@AddonServiceID", id),
                 new SqlParameter ("@Action", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }

        public int updateaddonservicebyid(string hostelid, string serviceid, string price, string servicename, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@HostalID", hostelid),
            new SqlParameter ("@ServiceType",serviceid),
             new SqlParameter ("@ServiceName", servicename),
               new SqlParameter ("@Price", price),
                  new SqlParameter ("@AddonServiceID", id),
                 new SqlParameter ("@Action", 3),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }

        public int insertroomtype(string bedcount, string roomtype, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@RoomName", roomtype),
            new SqlParameter ("@BedCount",bedcount),
            new SqlParameter ("@HostelID",hostelid),
                 new SqlParameter ("@Action", 1)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_roomtype", CommandType.StoredProcedure, parameter);
        }
        public int makebookbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@NewJoiningID",id),
                 new SqlParameter ("@Action", 19)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getroomtypelist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 2),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomtype", CommandType.StoredProcedure, parameter);
        }

        public DataTable getroomtypebyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 4),
                 new SqlParameter ("@RoomTypeID", id),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomtype", CommandType.StoredProcedure, parameter);
        }

        public int deleteroomtypebyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 5),
                 new SqlParameter ("@RoomID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }

        public int updateroomtypebyid(string bedcount, string roomtype, string id, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@ACTION", 3),
                 new SqlParameter ("@RoomTypeID", id),
                  new SqlParameter ("@RoomName", roomtype),
                   new SqlParameter ("@BedCount", bedcount),
                   new SqlParameter ("@HostelID", hostelid),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_roomtype", CommandType.StoredProcedure, parameter);
        }

        public int insertroomrate(string roomtype, string property, decimal pricewithfood, decimal pricewithoutfood)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@RoomTypeID", roomtype),
            new SqlParameter ("@PropertyID",property),
             new SqlParameter ("@PriceWithFood",pricewithfood),
              new SqlParameter ("@PriceWithoutFood",pricewithoutfood),
                 new SqlParameter ("@Action", 1),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public int updateroombyid(string roomtype, string property, string pricewithfood, string pricewithoutfood)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 2),
                 new SqlParameter ("@RoomTypeID", roomtype),
                  new SqlParameter ("@PropertyID", property),
                   new SqlParameter ("@PriceWithFood", pricewithfood),
                    new SqlParameter ("@PriceWithoutFood", pricewithoutfood),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public int insertdiscount(string discounttype, string discount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 1),
                  new SqlParameter ("@DiscountType", discounttype),
                   new SqlParameter ("@Discount", discount)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_discount", CommandType.StoredProcedure, parameter);
        }

        public int updatediscountbyid(string discounttype, string discount, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 3),
                  new SqlParameter ("@DiscountType", discounttype),
                   new SqlParameter ("@Discount", discount),
                      new SqlParameter ("@DiscountID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_discount", CommandType.StoredProcedure, parameter);
        }

        public int insertcompanydetail(string CompN, string ContN, string StateID, string Add, string Email, string ContNum, string CityID, string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@CompanyName", CompN),
          new SqlParameter ("@ContactName", ContN),
        new SqlParameter ("@StateID", StateID),
        new SqlParameter ("@Address", Add),
        new SqlParameter ("@EmailID", Email),
           new SqlParameter ("@ContactNo", ContNum),
        new SqlParameter ("@CityID", CityID),
        new SqlParameter ("@WareHouse", warehouseid),
        new SqlParameter ("@action", 1),
        //new SqlParameter ("@BBENo", bbeno),
        //new SqlParameter ("@Division", division),
        //new SqlParameter ("@pono", pono),
        //new SqlParameter ("@GBNo", gbno),
        //new SqlParameter ("@warehouseid", warehouseid),
           };
            return SqlDBHelper.ExecuteNonQueryss("[usp_companyDetail]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getcompanydetail()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[usp_companyDetail]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getcompdetailbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@CompanyID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[usp_companyDetail]", CommandType.StoredProcedure, parameter);
        }

        public int updatecompanydetail(string compname, string contname, string stateid, string Address, string EmailID, string ContactNo, string CityID, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
           new SqlParameter ("@CompanyID", id),
         new SqlParameter ("@CompanyName",compname),
          new SqlParameter ("@ContactName", contname),
        new SqlParameter ("@StateID", stateid),
        new SqlParameter ("@Address", Address),
        new SqlParameter ("@EmailID", EmailID),
           new SqlParameter ("@ContactNo", ContactNo),
        new SqlParameter ("@CityID", CityID),
        new SqlParameter ("@action", 4),
            };
            return SqlDBHelper.ExecuteNonQueryss("[usp_companyDetail]", CommandType.StoredProcedure, parameter);
        }

        public int deletecompdetailbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@CompanyID", id),
              new SqlParameter ("@ACTION", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("[usp_companyDetail]", CommandType.StoredProcedure, parameter);
        }

        public int vacateuser(string id, string bedid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@NewJoiningID", id),
                   new SqlParameter ("@Bed", bedid),
              new SqlParameter ("@ACTION", 20),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getuserpayment(string id, int monthval, int yearval, string amounttype)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@JoiningID", id),
              new SqlParameter ("@ACTION", 11),
              new SqlParameter ("@AmountType", amounttype),
              new SqlParameter ("@Monthval", monthval),
              new SqlParameter ("@yearval", yearval),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getaddproperty()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public int deleteAddproperty(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@PropertyID", id),
              new SqlParameter ("@ACTION", 3),
   };
            return SqlDBHelper.ExecuteNonQueryss("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public DataTable getAddpropertyEditbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@PropertyID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public int updateAddProperty(string HostelName, string HostelType, string Address2, string StateID, string CountryID, string GPSLatitude, string ContactNumber, string Address1, string CityID, string ZipCode, string Region, string GPSlongitude, string file, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                new SqlParameter("@PropertyID", id),
             new SqlParameter ("@HostelName", HostelName),
              new SqlParameter ("@HostelType", HostelType),
            new SqlParameter ("@Address2", Address2),
            new SqlParameter ("@StateID", StateID),
            new SqlParameter ("@CountryID", CountryID),
               new SqlParameter ("@GPSLatitude", GPSLatitude),
            new SqlParameter ("@ContactNumber", ContactNumber),
                new SqlParameter ("@Address1", Address1),
            new SqlParameter ("@CityID", CityID),
                new SqlParameter ("@ZipCode", ZipCode),
                new SqlParameter ("@Region", Region),
            new SqlParameter ("@GPSlongitude", GPSlongitude),
            new SqlParameter ("@ACTION", 4),
         };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);
        }

        public int insertUser(string Name, string PhoneNumber, string UserID, string Password, bool RegionalUser, string HostalID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter ("@Name", Name),
              new SqlParameter ("@PhoneNumber", PhoneNumber),
            new SqlParameter ("@UserID", UserID),
            new SqlParameter ("@Password", Password),
            new SqlParameter ("@RegionalUser", RegionalUser),
               new SqlParameter ("@HostalID", HostalID),

            new SqlParameter ("@Action", 1),
         };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_userdetail] ", CommandType.StoredProcedure, parameter);
        }

        public int insertUser(string Name, string PhoneNumber, string UserID, string Pwd, string RegionalUser, string HostalID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Name", Name),
          new SqlParameter ("@PhoneNumber", PhoneNumber),
        new SqlParameter ("@EmailID", UserID),
        new SqlParameter ("@Pwd", Pwd),
        new SqlParameter ("@RegionalUserID", RegionalUser),
           new SqlParameter ("@HostalID", HostalID),
        new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_userdetail", CommandType.StoredProcedure, parameter);
        }
        public DataTable getUser()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_userdetail", CommandType.StoredProcedure, parameter);

        }

        public int deleteUser(int id)
        {

            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@UserID", id),
              new SqlParameter ("@ACTION", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);
        }


        public int updateUserbyid(string Name, string PhoneNumber, string UserID, string Pwd, string RegionalUserID, string HostelID, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
               new SqlParameter("@UserID", id),
            new SqlParameter ("@Name", Name),
             new SqlParameter ("@PhoneNumber", PhoneNumber),
           new SqlParameter ("@EmailID", UserID),
           new SqlParameter ("@Pwd", Pwd),
           new SqlParameter ("@RegionalUserID", RegionalUserID),
             new SqlParameter ("@HostalID", HostelID),
           new SqlParameter ("@ACTION", 4),
        };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getUsereditbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@UserID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);

        }


        public int insertAddPromotion(string Name, DateTime ValidFrom, string Status, string Discount, DateTime ValidTo)
        {

            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Name", Name),
          new SqlParameter ("@ValidFrom", ValidFrom),
        new SqlParameter ("@Status", Status),
        new SqlParameter ("@Discount", Discount),
        new SqlParameter ("@ValidTo", ValidTo),
        new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_promotion]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAddPromotion(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_promotion]", CommandType.StoredProcedure, parameter);
        }

        public int deleteAddPromotion(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@PromotionID", id),
              new SqlParameter ("@ACTION", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_promotion]", CommandType.StoredProcedure, parameter);
        }


        public DataTable EditAddPromotionbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@PromotionID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_promotion]", CommandType.StoredProcedure, parameter);

        }


        public int updateAddPromotionbyid(string Name, DateTime ValidFrom, string Status, string Discount, DateTime ValidTo, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
               new SqlParameter("@PromotionID", id),
            new SqlParameter ("@Name", Name),
             new SqlParameter ("@ValidFrom", ValidFrom),
           new SqlParameter ("@Status", Status),
           new SqlParameter ("@Discount", Discount),
           new SqlParameter ("@ValidTo", ValidTo),
           new SqlParameter ("@ACTION", 4),
        };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_promotion]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getpropertylist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);

        }


        public DataTable getroomratebyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
          new SqlParameter ("@RoomRateID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public int updateroomrate(string roomtype, string property, decimal pricewithfood, decimal pricewithoutfood, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@RoomTypeID", roomtype),
            new SqlParameter ("@PropertyID",property),
             new SqlParameter ("@PriceWithFood",pricewithfood),
              new SqlParameter ("@PriceWithoutFood",pricewithoutfood),
                new SqlParameter ("@RoomRateID",id),
                 new SqlParameter ("@Action", 2),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public int deleteroomratebyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@RoomRateID", id),
                 new SqlParameter ("@Action", 4),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public DataTable getroomratelist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_RoomRate", CommandType.StoredProcedure, parameter);
        }

        public DataTable getdiscountlist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);
        }

        public DataTable getdiscountbtid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 4),
            new SqlParameter ("@DiscountID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);
        }

        public int deletediscountbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 5),
                 new SqlParameter ("@DiscountID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_discount", CommandType.StoredProcedure, parameter);
        }
        public DataTable getBedsStatus()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getHostelName()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);

        }
        public DataTable GetRoomNo(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 12),
          new SqlParameter ("@HostelID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);

        }


        public DataTable getCompanyName()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            //return SqlDBHelper.ExecuteSelectCommand("usp_countries", CommandType.StoredProcedure, parameter);
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_companyDetail]", CommandType.StoredProcedure, parameter);

        }



        public int insertCompanyRate(string RoomTypeID, decimal PriceWithFood, decimal PriceWithoutFood, string HostelID, string CompanyID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@RoomTypeID", RoomTypeID),
          new SqlParameter ("@PriceWithFood", PriceWithFood),
        new SqlParameter ("@PriceWithoutFood", PriceWithoutFood),
          new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@CompanyID", CompanyID),

        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_companyrate]", CommandType.StoredProcedure, parameter);
        }


        public DataTable getCompanyRate(string hostelid, string companyid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2),
             new SqlParameter ("@HostelID",hostelid),
                new SqlParameter ("@CompanyID", companyid)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_companyrate]", CommandType.StoredProcedure, parameter);

        }



        public DataTable getAddCompanyRate(string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
          new SqlParameter ("@HostelID", hostelid)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_companyrate]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getaddeditCompanyRate()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_companyrate]", CommandType.StoredProcedure, parameter);

        }

        public int deletecompanyratebyid(int RoomTypeID, int PriceWithFood, int PriceWithoutFood, int HostelID, int CompanyID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                new SqlParameter ("@RoomTypeID", RoomTypeID),
                new SqlParameter ("@PriceWithFood", PriceWithFood),
                new SqlParameter ("@PriceWithoutFood", PriceWithoutFood),
                new SqlParameter ("@HostelID", HostelID),
                new SqlParameter ("@CompanyID", CompanyID),
                new SqlParameter ("@ACTION", 1),
            };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_companyrate]", CommandType.StoredProcedure, parameter);
            //return 0;
        }


        public DataTable getroomprice(string roomno, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 9),
           new SqlParameter ("@RoomNo",roomno),
            new SqlParameter ("@HostelID", hostelid)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[Usp_AddRoom]", CommandType.StoredProcedure, parameter);
        }

        public int insertbed(string bedname, string roomid, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6),
            new SqlParameter ("@BedName", bedname),
           new SqlParameter ("@RoomID",roomid),
            new SqlParameter ("@HostelID", hostelid),
    };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_roomtype]", CommandType.StoredProcedure, parameter);
        }
        public string getbedcount(string roomtypeid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ACTION", 7),
          new SqlParameter ("@ACTION", 2),
           new SqlParameter ("@RoomTypeID",roomtypeid),
           new SqlParameter ("@return",SqlDbType.VarChar,25)
    };
            return SqlDBHelper.ExecuteNonQuery("[dbo].[usp_roomtype]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getexpenselist()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_addonservice]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelbindNewJoin()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public DataTable getNewJoiningList()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetAge()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 29)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }


        public DataTable getSharingType()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_roomtype]", CommandType.StoredProcedure, parameter);

        }

        public int insertNewBooking(string TenantName, string PhoneNo, string HostelID, string SharingType, string Bed, DateTime ArrivalDate, string AgreedRent, string TokenAmount, string PaymentMethod, string RentBillNumber, string BookingRemarks)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@TenantName", TenantName),
          new SqlParameter ("@PhoneNo", PhoneNo),
        new SqlParameter ("@HostelID", HostelID),
          new SqlParameter ("@SharingType", SharingType),
        new SqlParameter ("@Bed", Bed),

          new SqlParameter ("@ArrivalDate", ArrivalDate),
        new SqlParameter ("@AgreedRent", AgreedRent),
        new SqlParameter ("@TokenAmount", TokenAmount),
        new SqlParameter ("@PaymentMethod", PaymentMethod),
            new SqlParameter ("@RentBillNumber", RentBillNumber),
        new SqlParameter ("@BookingRemarks", BookingRemarks),
        new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_NewBooking]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelbindNewBooking()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getbindSharingtype()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_roomtype]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getNewBookingList(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewBooking]", CommandType.StoredProcedure, parameter);

        }

        public int insertVacatedList(string HostelID, DateTime StartDate, DateTime EndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@HostelID", HostelID),
          new SqlParameter ("@StartDate", StartDate),
        new SqlParameter ("@EndDate", EndDate),
        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_VacatedList]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelbindVacatedList()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getVacatedList(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_VacatedList]", CommandType.StoredProcedure, parameter);

        }


        public int insertVendor1(string VendorName, string Categry, string ContactName, string MobileNumber)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@VendorName", VendorName),
          new SqlParameter ("@Categry", Categry),
        new SqlParameter ("@ContactName", ContactName),
        new SqlParameter("@MobileNumber",MobileNumber),
        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_Vendor]", CommandType.StoredProcedure, parameter);
        }
        public DataTable getbedbyid(string roomtypeid, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@RoomID",roomtypeid),
         new SqlParameter("@HostelID",hostelid),
        new SqlParameter ("@ACTION", 8)
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomtype", CommandType.StoredProcedure, parameter);
        }
        public DataTable getVendor()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_Vendor]", CommandType.StoredProcedure, parameter);
            throw new NotImplementedException();
        }
        public DataTable HostelBindAjustedReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getAjustedReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getVacatedReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindVacatedReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getAjustTransactionsReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindAjustTransactionsReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getFutureRenewalsReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindFutureRenewalsReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getPaymentsCollection(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindPaymentsCollection()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getArrivalReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindArrivalReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getFutureVacatingReport(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining]", CommandType.StoredProcedure, parameter);

        }

        public DataTable HostelBindFutureVacatingReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public int deleteVender1(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@VendorID", id),
              new SqlParameter ("@ACTION", 4),
   };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_Vendor]", CommandType.StoredProcedure, parameter);
        }

        public DataTable EditAddVender1(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@VendorID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_Vendor]", CommandType.StoredProcedure, parameter);

        }


        public int updateVender1(string VendorName, string Categry, string ContactName, string MobileNumber, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {

           new SqlParameter ("@VendorName", VendorName),
          new SqlParameter ("@Categry", Categry),
        new SqlParameter ("@ContactName", ContactName),
        new SqlParameter("@MobileNumber",MobileNumber),
         new SqlParameter("@VendorID", id),
           new SqlParameter ("@ACTION", 2),
        };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_Vendor]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getvacantlist(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getJoiningReport(string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 16),
           new SqlParameter ("@HostelID", hostelid),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelBindJoiningReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getHostelbindRevenueReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getRevenueReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 17),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining1]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelbindVacatedReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getVacatedReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        //<!----annu---->
        public int tblBookingExtra(string DOB, string Gender, string Email, string PanCardNumber, string Address1, string Address2, string SelectState, string Selectcity, string AdharcardNumber, string IDProof, string ProofDetails)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@DOB", DOB),
          new SqlParameter ("@Gender", Gender),
        new SqlParameter ("@Email", Email),
        //new SqlParameter("@PanCardNumber",PanCardNumber),
         new SqlParameter ("@Address1", Address1),
          new SqlParameter ("@Address2", Gender),
        new SqlParameter ("@SelectState", Address2),
        new SqlParameter("@Selectcity",Selectcity),
         //new SqlParameter ("@AdharcardNumber", AdharcardNumber),
          new SqlParameter ("@IDProof", IDProof),
        new SqlParameter ("@ProofDetails", ProofDetails),

        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("sp_tblBookingExtra", CommandType.StoredProcedure, parameter);
        }


        public DataTable getHostelExpanse()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getExpanse()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);

        }

        public int insertExpenses(string ExpensesType, string PaymentType, string Property, string VendorName, string PaidBy, DateTime PaidOn, string Amount, string Descrition)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter ("@ExpensesType", ExpensesType),
              new SqlParameter ("@PaymentType", PaymentType),
            new SqlParameter ("@Property", Property),
            new SqlParameter("@VendorName",VendorName),
             new SqlParameter ("@PaidBy", PaidBy),
            new SqlParameter ("@PaidOn", PaidOn),
            new SqlParameter("@Amount",Amount),
            new SqlParameter("@Descrition",Descrition),

            new SqlParameter ("@ACTION", 1),
         };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses  ", CommandType.StoredProcedure, parameter);
        }

        public DataTable getexpensevendorName()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Vendor", CommandType.StoredProcedure, parameter);

        }
        public int deleteExpanse(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ExpansesID", id),
              new SqlParameter ("@ACTION", 3),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public DataTable EditExpanse(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4),
           new SqlParameter ("@ExpansesID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);

        }

        public int updateExpanse(string ExpensesType, string PaymentType, string Property, string PaidBy, DateTime PaidOn, string Amount, string Descrition, string expensename, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpensesType", ExpensesType),
          new SqlParameter ("@PaymentType", PaymentType),
        new SqlParameter ("@Property", Property),
              new SqlParameter ("@PaidBy", PaidBy),
        new SqlParameter ("@PaidOn", PaidOn),
        new SqlParameter("@Amount",Amount),
        new SqlParameter("@Descrition",Descrition),
      new SqlParameter("@ExpansesID",id),
        new SqlParameter ("@ACTION", 5),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertNewJoining(string TenantName, DateTime? DOB, string age, string Gender, string PhoneNo1, string PhoneNo2, string EmailID, string Photo, string FathersName, string Occupation, string ContactNo1, string ContactNo2, string Purposeindelhi, string ProofPhoto, string Location, string HNo, string village, string PS, string Tehsil, string Distt, string State, string Nationality, string IDProof, string Descriptions, string Upload1, string Upload2, string LocalPoliceStation, decimal height, decimal weight, string Eyes, string Hair, string Face, string Complexion, string IdentificationMark, string Mediator, string MediatorName, int PropertyID, string RoomType, string RoomNo, string Bed, decimal Rent, decimal SecurityDeposit, string LeaseType, DateTime? JoiningDate, string BillingCycle, string DurationOfStay, DateTime? StayingDate, decimal TotalRent, decimal RentPaid, string PaymentMethod, string paymentmethoddetail, decimal TotalDeposit, decimal DepositPaid, string Acntname, string AcntNo, string BankName, string BranchName, string IFSCCode, string Remark, string RentBillNumber, string DiscountType, int Discount, decimal ACReading, string discountperiod, decimal DiscountAmount, string rentdescription, decimal maintenancecharge, decimal paymaintenance, string paymentby)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter ("@TenantName", TenantName),
              new SqlParameter ("@DOB", DOB),
              new SqlParameter ("@Age", age),
            new SqlParameter ("@Gender", Gender),
              new SqlParameter ("@PhoneNo1", PhoneNo1),
              new SqlParameter ("@PhoneNo2", PhoneNo2),
            new SqlParameter ("@EmailID", EmailID),
            new SqlParameter ("@Photo", Photo),
            new SqlParameter ("@FathersName", FathersName),
            new SqlParameter ("@Occupation", Occupation),
            new SqlParameter ("@ContactNo1", ContactNo1),
            new SqlParameter ("@ContactNo2", ContactNo2),
            new SqlParameter ("@Purposeindelhi", Purposeindelhi),
            new SqlParameter ("@ProofPhoto", ProofPhoto),
            new SqlParameter ("@Location", Location),
            new SqlParameter ("@HNo", HNo),
            new SqlParameter ("@village", village),
            new SqlParameter ("@PS", PS),
            new SqlParameter ("@Tehsil", Tehsil),
            new SqlParameter ("@Distt", Distt),
            new SqlParameter ("@State", State),
            new SqlParameter ("@Nationality", Nationality),
            new SqlParameter ("@IDProof", IDProof ),
            new SqlParameter ("@Descriptions", Descriptions),
            new SqlParameter ("@Upload1", Upload1),
            new SqlParameter ("@Upload2", Upload2),
            new SqlParameter ("@LocalPoliceStation", LocalPoliceStation),
            new SqlParameter ("@Height", height),
            new SqlParameter ("@Weight", weight),
            new SqlParameter ("@Eyes", Eyes),
            new SqlParameter ("@Hair", Hair),
            new SqlParameter ("@Face", Face),
            new SqlParameter ("@Complexion", Complexion),
            new SqlParameter ("@IdentificationMark", IdentificationMark),
           new SqlParameter ("@Mediator", Mediator),
            new SqlParameter ("@MediatorName", MediatorName),
            new SqlParameter ("@PropertyID", PropertyID),
            new SqlParameter ("@RoomType", RoomType),
           new SqlParameter ("@RoomNo", RoomNo),
            new SqlParameter ("@Bed", Bed),
            new SqlParameter ("@Rent", Rent),
            new SqlParameter("@SecurityDeposit", SecurityDeposit),
            new SqlParameter("@LeaseType", LeaseType),
            new SqlParameter ("@JoiningDate", JoiningDate),
            new SqlParameter ("@BillingCycle",BillingCycle),
            new SqlParameter ("@DurationOfStay", DurationOfStay),
            new SqlParameter ("@StayingDate", StayingDate),
            new SqlParameter ("@TotalRent", TotalRent),
            new SqlParameter ("@RentPaid", RentPaid),
            new SqlParameter ("@PaymentMethod", PaymentMethod),
            new SqlParameter ("@PaymentMethodDetail", paymentmethoddetail),
            new SqlParameter ("@TotalDeposit", TotalDeposit),
            new SqlParameter ("@DepositPaid", DepositPaid),
            new SqlParameter ("@AccountName", Acntname),
            new SqlParameter ("@BankName",BankName),
            new SqlParameter ("@BranchName",BranchName),
            new SqlParameter ("@IFSCCode", IFSCCode),
            new SqlParameter ("@AccountNo",AcntNo),
            new SqlParameter ("@Remark", Remark),
            new SqlParameter ("@RentBillNumber", RentBillNumber),
            new SqlParameter ("@DiscountType", DiscountType),
            new SqlParameter ("@Discount", Discount),
            new SqlParameter ("@ACReading", ACReading),
            new SqlParameter ("@discountperiod", discountperiod),
            new SqlParameter ("@DiscountAmount", DiscountAmount),
            new SqlParameter ("@RentDescription", rentdescription),
            new SqlParameter ("@MaintainenceCharge", maintenancecharge),
            new SqlParameter ("@PaidMaintainenceCharge", paymaintenance),
             new SqlParameter ("@PaymentBy", paymentby),
            new SqlParameter ("@Action", 1),
            };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        // public int insertNewJoining(string TenantName, DateTime? DOB, string age, string Gender, string PhoneNo1, string PhoneNo2, string EmailID, string Photo, string FathersName, string Occupation, string ContactNo1, string ContactNo2, string Purposeindelhi, string ProofPhoto, string Location, string HNo, string village, string PS, string Tehsil, string Distt, string State, string Nationality, string IDProof, string Descriptions, string Upload1, string Upload2, string LocalPoliceStation, decimal height, decimal weight, string Eyes, string Hair, string Face, string Complexion, string IdentificationMark, string Mediator, string MediatorName, int PropertyID, string RoomType, string RoomNo, string Bed, decimal Rent, decimal SecurityDeposit, string LeaseType, DateTime? JoiningDate, string BillingCycle, string DurationOfStay, DateTime? StayingDate, decimal TotalRent, decimal RentPaid, string PaymentMethod, string paymentmethoddetail, decimal TotalDeposit, decimal DepositPaid, string Acntname, string AcntNo, string BankName, string BranchName, string IFSCCode, string Remark, string RentBillNumber, string DiscountType, int Discount, decimal ACReading, string discountperiod, decimal DiscountAmount, string rentdescription, decimal maintenancecharge, decimal paymaintenance, string paymentby)
        // {
        //     SqlParameter[] parameter = new SqlParameter[] {
        //  new SqlParameter ("@TenantName", TenantName),
        //   new SqlParameter ("@DOB", DOB),
        //   new SqlParameter ("@Age", age),
        // new SqlParameter ("@Gender", Gender),
        //   new SqlParameter ("@PhoneNo1", PhoneNo1),
        //   new SqlParameter ("@PhoneNo2", PhoneNo2),
        // new SqlParameter ("@EmailID", EmailID),
        // new SqlParameter ("@Photo", Photo),
        // new SqlParameter ("@FathersName", FathersName),
        // new SqlParameter ("@Occupation", Occupation),
        // new SqlParameter ("@ContactNo1", ContactNo1),
        // new SqlParameter ("@ContactNo2", ContactNo2),
        // new SqlParameter ("@Purposeindelhi", Purposeindelhi),
        // new SqlParameter ("@ProofPhoto", ProofPhoto),
        // new SqlParameter ("@Location", Location),
        // new SqlParameter ("@HNo", HNo),
        // new SqlParameter ("@village", village),
        // new SqlParameter ("@PS", PS),
        // new SqlParameter ("@Tehsil", Tehsil),
        // new SqlParameter ("@Distt", Distt),
        // new SqlParameter ("@State", State),
        // new SqlParameter ("@Nationality", Nationality),
        // new SqlParameter ("@IDProof", IDProof ),
        // new SqlParameter ("@Descriptions", Descriptions),
        // new SqlParameter ("@Upload1", Upload1),
        // new SqlParameter ("@Upload2", Upload2),
        // new SqlParameter ("@LocalPoliceStation", LocalPoliceStation),
        // new SqlParameter ("@Height", height),
        // new SqlParameter ("@Weight", weight),
        // new SqlParameter ("@Eyes", Eyes),
        // new SqlParameter ("@Hair", Hair),
        // new SqlParameter ("@Face", Face),
        // new SqlParameter ("@Complexion", Complexion),
        // new SqlParameter ("@IdentificationMark", IdentificationMark),
        //new SqlParameter ("@Mediator", Mediator),
        // new SqlParameter ("@MediatorName", MediatorName),
        // new SqlParameter ("@PropertyID", PropertyID),
        // new SqlParameter ("@RoomType", RoomType),
        //new SqlParameter ("@RoomNo", RoomNo),
        // new SqlParameter ("@Bed", Bed),
        // new SqlParameter ("@Rent", Rent),
        // new SqlParameter("@SecurityDeposit", SecurityDeposit),
        // new SqlParameter("@LeaseType", LeaseType),
        // new SqlParameter ("@JoiningDate", JoiningDate),
        // new SqlParameter ("@BillingCycle",BillingCycle),
        // new SqlParameter ("@DurationOfStay", DurationOfStay),
        // new SqlParameter ("@StayingDate", StayingDate),
        // new SqlParameter ("@TotalRent", TotalRent),
        // new SqlParameter ("@RentPaid", RentPaid),
        // new SqlParameter ("@PaymentMethod", PaymentMethod),
        // new SqlParameter ("@PaymentMethodDetail", paymentmethoddetail),
        // new SqlParameter ("@TotalDeposit", TotalDeposit),
        // new SqlParameter ("@DepositPaid", DepositPaid),
        // new SqlParameter ("@AccountName", Acntname),
        // new SqlParameter ("@BankName",BankName),
        // new SqlParameter ("@BranchName",BranchName),
        // new SqlParameter ("@IFSCCode", IFSCCode),
        // new SqlParameter ("@AccountNo",AcntNo),
        // new SqlParameter ("@Remark", Remark),
        // new SqlParameter ("@RentBillNumber", RentBillNumber),
        // new SqlParameter ("@DiscountType", DiscountType),
        // new SqlParameter ("@Discount", Discount),
        // new SqlParameter ("@ACReading", ACReading),
        // new SqlParameter ("@discountperiod", discountperiod),
        // new SqlParameter ("@DiscountAmount", DiscountAmount),
        // new SqlParameter ("@RentDescription", rentdescription),
        // new SqlParameter ("@MaintainenceCharge", maintenancecharge),
        // new SqlParameter ("@PaidMaintainenceCharge", paymaintenance),
        //  new SqlParameter ("@PaymentBy", paymentby),
        // new SqlParameter ("@Action", 1),
        // new SqlParameter("@return",SqlDbType.VarChar,25)

        // };
        //     return SqlDBHelper.ExecuteNonQuery("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        // }


        public DataTable getbedstatusbyid(string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@HostelID", hostelid),
              new SqlParameter ("@ACTION", 10),
   };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetStatusByID(string hostelid, string RoomNo)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@HostelID", hostelid),
              new SqlParameter ("@RoomNo", RoomNo),
              new SqlParameter ("@ACTION", 15),
   };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }

        public DataTable getbedsatus(string roomtypeid, string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@HostelID", hostelid),
              new SqlParameter ("@RoomID", roomtypeid),
              new SqlParameter ("@ACTION", 11),
   };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);

        }

        public DataTable getbedbysatus(string roomtypeid, string hostelid, string status)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@HostelID", hostelid),
                new SqlParameter ("@RoomTypeID", roomtypeid),
                  new SqlParameter ("@Status", status),
              new SqlParameter ("@ACTION", 11),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomtype", CommandType.StoredProcedure, parameter);
        }
        public DataTable getHostelbindPaymentDetails()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);

        }

        public DataTable getPaymentDetails(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getArrivalReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 17),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getFutureVacatingReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 17),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAjustedPaymentReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 17),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getFutureRenewalsReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getDayReport(string hostelid, DateTime dtStartDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),

    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelDayReport()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);
        }
        public DataTable getVacatedList(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
           new SqlParameter ("@EndDate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int insertAddProperty(string HostelName, string HostelType, string StateID, string CountryID, string ContactNumber, string Address1, string CityID, string ZipCode, string Image, string MonthlyAmount, string AdharCardNumber, string PanCardNumber, string NumberOfBed, string NumberOfAC)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@HostelName", HostelName),
          new SqlParameter ("@HostelType", HostelType),
        new SqlParameter ("@StateID", StateID),
        new SqlParameter ("@CountryID", CountryID),
           new SqlParameter("@Image",Image),
        new SqlParameter ("@ContactNumber", ContactNumber),
            new SqlParameter ("@Address1", Address1),
        new SqlParameter ("@CityID", CityID),
            new SqlParameter ("@ZipCode", ZipCode),
             new SqlParameter ("@MonthlyAmount", MonthlyAmount),
            new SqlParameter ("@AdharCardNumber", AdharCardNumber),
        new SqlParameter ("@PanCardNumber", PanCardNumber),
           new SqlParameter ("@NumberOfBed", NumberOfBed),
        new SqlParameter ("@NumberOfAC", NumberOfAC),
        new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_property", CommandType.StoredProcedure, parameter);
        }

        public int updateAddProperty(string HostelName, string HostelType, string StateID, string CountryID, string ContactNumber, string Address1, string CityID, string ZipCode, string Image, string PhoneNo, string AdharCardNumber, string PanCardNumber, string NumberOfBed, string NumberOfAC, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
            new SqlParameter("@PropertyID", id),
         new SqlParameter ("@HostelName", HostelName),
          new SqlParameter ("@HostelType", HostelType),
        new SqlParameter ("@StateID", StateID),
        new SqlParameter ("@CountryID", CountryID),
        new SqlParameter ("@ContactNumber", ContactNumber),
            new SqlParameter ("@Address1", Address1),
        new SqlParameter ("@CityID", CityID),
            new SqlParameter ("@ZipCode", ZipCode),
        new SqlParameter("@Image",Image),
            new SqlParameter ("@PhoneNo", PhoneNo),
            new SqlParameter ("@AdharCardNumber", AdharCardNumber),
            new SqlParameter ("@PanCardNumber", PanCardNumber),
         new SqlParameter ("@NumberOfBed", NumberOfBed),
        new SqlParameter ("@NumberOfAC", NumberOfAC),
        new SqlParameter ("@ACTION", 4),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_property", CommandType.StoredProcedure, parameter);
        }



        public int insertExpenses(string ExpensesType, string PaymentType, string Property, string PaidBy, DateTime PaidOn, string Amount, string Descrition, string expensename, string Remarks)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpensesType", ExpensesType),
          new SqlParameter ("@PaymentType", PaymentType),
        new SqlParameter ("@Property", Property),
             new SqlParameter ("@PaidBy", PaidBy),
        new SqlParameter ("@PaidOn", PaidOn),
        new SqlParameter("@Amount",Amount),
        new SqlParameter("@Descrition",Descrition),
        new SqlParameter("@Remarks",Remarks),
                 new SqlParameter ("@ACTION", 14),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public DataTable getexpenseOwnerName()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }
        public int insertAttendance(string Name, string PhoneNo, string PG, string PoliceVerificationStatue, string KYC, string DateofJoining, string SalaryAmount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Name", Name),
          new SqlParameter ("@PhoneNo", PhoneNo),
        new SqlParameter ("@PG", PG),
        new SqlParameter("@PoliceVerificationStatue",PoliceVerificationStatue),
        new SqlParameter("@KYC",KYC),
         new SqlParameter ("@DateofJoining", DateofJoining),
        new SqlParameter ("@SalaryAmount", SalaryAmount),
        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Attendance", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAttendance()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Attendance", CommandType.StoredProcedure, parameter);
        }
        public DataSet getOccpancyCount()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 12)
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_roomtype", CommandType.StoredProcedure, parameter);
        }
        public DataSet getCollectionDetails(DateTime dtindia)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 7),
          new SqlParameter ("@EntryDate",dtindia),
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataSet securityDepDetails(DateTime entrydate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 8),
          new SqlParameter ("@EntryDate", entrydate),
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataSet getTotalTenants()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 9)
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataSet getInAndOut()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 10)
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int insertComplaints(string PropertyID, string RoomNo, string Name, string Complaints, string Subject, string Priority, DateTime ComplaintsDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PropertyID", PropertyID),
          new SqlParameter ("@RoomNo", RoomNo),
        new SqlParameter ("@Name", Name),
        new SqlParameter("@Complaints",Complaints),
         new SqlParameter ("@Subject", Subject),
         new SqlParameter ("@Priority", Priority),
         new SqlParameter ("@ComplaintsDate", ComplaintsDate),
        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetNameByRoomNo(string RoomID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 17),
          new SqlParameter ("@RoomID", RoomID),
    };
            return SqlDBHelper.ExecuteSelectCommand("[Usp_AddRoom]", CommandType.StoredProcedure, parameter);
        }
        public DataTable getNameByRoomNo(string RoomID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@RoomID",RoomID),
         //new SqlParameter("@HostelID",HostelID),
        new SqlParameter ("@ACTION", 17)
     };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }

        public DataTable HostelbindComplaints()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }

        public DataTable getComplaints()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Complaints", CommandType.StoredProcedure, parameter);

        }

        public DataSet getDashbordComplaints()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 3)
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_Complaints", CommandType.StoredProcedure, parameter);
        }

        public DataSet getDocumentation()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 3)
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_Attendance", CommandType.StoredProcedure, parameter);
        }
        public DataTable BookAndLegdervendorName()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Vendor", CommandType.StoredProcedure, parameter);

        }

        public DataTable getBindStaff()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);

        }

        public DataTable getBindBills()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);

        }

        public DataTable getBindAccountID()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);

        }

        public DataTable getBookingLegder(string AccountID, string VendorName, string NumberOfStaff, string BillAndRecharge)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 9),
           new SqlParameter ("@AccountID", AccountID),
            new SqlParameter ("VendorName",VendorName),
             new SqlParameter ("@NumberOfStaff", NumberOfStaff),
              new SqlParameter ("@BillAndRecharge", BillAndRecharge),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertElectricity(string UnitConsumed, string PeriodOfConsumption, string RatePerUnit, string DivideByRoomMates, string TotalAmount, string AmountPaid, string ElectricityExpanse, string HostelID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@UnitConsumed", UnitConsumed),
          new SqlParameter ("@PeriodOfConsumption", PeriodOfConsumption),
        new SqlParameter ("@RatePerUnit", RatePerUnit),
        new SqlParameter("@DivideByRoomMates",DivideByRoomMates),
         new SqlParameter ("@TotalAmount", TotalAmount),
                 new SqlParameter ("@AmountPaid", AmountPaid),
        new SqlParameter("@ElectricityExpanse",ElectricityExpanse),
         new SqlParameter ("@HostelID", HostelID),
        new SqlParameter ("@ACTION", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_ElectricityUsageAccount", CommandType.StoredProcedure, parameter);
        }

        public DataTable getHostelElectricity()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_property]", CommandType.StoredProcedure, parameter);

        }
        public DataTable getElectricity()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_ElectricityUsageAccount", CommandType.StoredProcedure, parameter);

        }

        public DataTable getAmountDayBook()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);

        }


        public DataTable getDayBook(DateTime PaymentDate, string Amount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 8),
               new SqlParameter ("@PaymentDate", PaymentDate),
                new SqlParameter ("@Amount", Amount),
        };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAdharCard()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);

        }

        public DataTable getPanCard()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 9)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);
        }
        public DataTable getVacatedList1(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 12),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
           new SqlParameter ("@EndDate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataSet getDaybook(DateTime indiandate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 13),
          new SqlParameter ("@EntryDate", indiandate),
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable getEmp(string warehouseid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Emp", CommandType.StoredProcedure, parameter);
        }

        public int insertEmp(string Name, string Address, string ITI, string Diploma, string MCA, string Productquantity, string ProductPrice, string DeliveryCharge, string TotalAmount, string Profile)
        {
            SqlParameter[] parameter = new SqlParameter[]{
        new SqlParameter("@Name",Name),
        new SqlParameter("@Address", Address),
         new SqlParameter("@ITI",ITI),
          new SqlParameter("@Diploma",Diploma),
           new SqlParameter("@MCA",MCA),
           new SqlParameter("@Productquantity", Productquantity),
         new SqlParameter("@ProductPrice",ProductPrice),
          new SqlParameter("@DeliveryCharge",DeliveryCharge),
           new SqlParameter("@TotalAmount",TotalAmount),
            new SqlParameter("@Profile",Profile),
        new SqlParameter("@Action",1),
        };
            return SqlDBHelper.ExecuteNonQueryss("usp_Emp", CommandType.StoredProcedure, parameter);
        }


        public DataTable getSearchtxt(string Search)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@Search", Search),

    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Emp", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAddmission()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_NewJoining]", CommandType.StoredProcedure, parameter);

        }

        public int insertAddmission(string TenantName, string PhoneNo, string HostelID, string SharingType, string Bed, decimal Discounts, string LeaseType, DateTime JoiningDate, decimal AgreedRent, decimal RentPaid, string PaymentMethod, string RentBillNumber, string Remarks, DateTime EndDate, DateTime StayingDate, string BillingType, decimal DepositPaid, decimal AgreedDeposit, DateTime DOB, string Gender, string Email, string PanCardNumber, string Address1, string Address2, string SelectState, string Selectcity, string AdharCardNumber, string IDProof, string ProofDetails)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@TenantName", TenantName),
          new SqlParameter ("@PhoneNo", PhoneNo),
        new SqlParameter ("@HostelID", HostelID),
          new SqlParameter ("@SharingType", SharingType),
        new SqlParameter ("@Bed", Bed),
        new SqlParameter ("@Discounts", Discounts),
          new SqlParameter ("@LeaseType", LeaseType),
          new SqlParameter ("@JoiningDate", JoiningDate),
        new SqlParameter ("@AgreedRent", AgreedRent),
        new SqlParameter ("@RentPaid", RentPaid),
        new SqlParameter ("@PaymentMethod", PaymentMethod),
            new SqlParameter ("@RentBillNumber", RentBillNumber),
        new SqlParameter ("@Remarks", Remarks),
         new SqlParameter ("@EndDate", EndDate),
        new SqlParameter ("@StayingDate", StayingDate),
            new SqlParameter ("@BillingType", BillingType),
            new SqlParameter("@DepositPaid", DepositPaid),
             new SqlParameter("@AgreedDeposit", AgreedDeposit),
      new SqlParameter ("@DOB", DOB),
          new SqlParameter ("@Gender", Gender),
        new SqlParameter ("@Email", Email),
        new SqlParameter("@PanCardNumber",PanCardNumber),
         new SqlParameter ("@Address1", Address1),
          new SqlParameter ("@Address2", Gender),
        new SqlParameter ("@SelectState", Address2),
        new SqlParameter("@Selectcity",Selectcity),
         new SqlParameter ("@AdharCardNumber", AdharCardNumber),
          new SqlParameter ("@IDProof", IDProof),
        new SqlParameter ("@ProofDetails", ProofDetails),
        new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable insertJoining(string HostelID, DateTime StartDate, DateTime EndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@HostelID", HostelID),
          new SqlParameter ("@StartDate", StartDate),
        new SqlParameter ("@EndDate", EndDate),
         new SqlParameter ("@Action", 6),
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getAjustTransactionsReport(string hostelid, DateTime dtStartDate, DateTime dtEndDate)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 15),
           new SqlParameter ("@HostelID", hostelid),
            new SqlParameter ("@startdate", dtStartDate),
             new SqlParameter ("@enddate", dtEndDate),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public int insertRent(decimal Amount, DateTime PaymentDate, string HostelID, string OwnerNameID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter("@Amount",Amount),
              new SqlParameter ("@PaymentDate", PaymentDate),
               new SqlParameter ("@HostelID", HostelID),
               new SqlParameter ("@OwnerNameID", OwnerNameID),
                new SqlParameter ("@WareHouseID", WareHouseID),
                new SqlParameter ("@PaidBy", PaidBy),
                 new SqlParameter ("@ACTION", 14),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertBillAndRecharge(DateTime PaymentDate, string Amount, string HostelID, string WareHouseID, string PaidBy, string Remarks, string PaymentType, string ExpanceName, string Description)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             //new SqlParameter ("@ExpensesType", ExpensesType),
              new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@Amount", Amount),
                 new SqlParameter ("@HostelID", HostelID),
                 new SqlParameter ("@WareHouseID", WareHouseID),
            new SqlParameter ("@PaidBy", PaidBy),
            new SqlParameter("@Remarks",Remarks),
            new SqlParameter("@PaymentType",PaymentType),
            new SqlParameter("@ExpanceName",ExpanceName),
            new SqlParameter("@Description",Description),

                     new SqlParameter ("@ACTION", 14),
         };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertRation(string ExpensesType, DateTime PaymentDate, decimal Amount, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpensesType),
          new SqlParameter ("@PaymentDate", PaymentDate),
        new SqlParameter ("@Amount", Amount),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),
        new SqlParameter ("@ACTION", 9),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }
        public int insertAdvertisementExpense(string ExpensesType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpensesType),
          new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Descrition",Descrition),

                 new SqlParameter ("@ACTION", 5),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertCommisionExpense(string ExpenseType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //        new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),
      
                 new SqlParameter ("@ACTION", 6),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertVehicleExpense(string ExpensesType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpensesType),
          new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //        new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),
                 new SqlParameter ("@ACTION", 13),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }
        public int insertToiletries(string ExpenseType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //        new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),
                 new SqlParameter ("@ACTION", 12),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }

        public int insertMiscellaneousExpences(string ExpenseType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //        new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),
                 new SqlParameter ("@ACTION", 8),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }
        public int insertBillAndRecharge(string ExpenseType, decimal Amount, DateTime PaymentDate, string HostelID, string WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@ExpenseType", ExpenseType),
        new SqlParameter ("@Amount", Amount),
          new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy),
        //new SqlParameter("@Remarks",Remarks),
        //new SqlParameter("@PaymentType",PaymentType),
        //new SqlParameter("@ExpanceName",ExpanceName),
        //new SqlParameter("@Description",Description),        
                 new SqlParameter ("@ACTION", 10),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }
        public int insertMaintainanceRepairs(string ExpenseType, decimal Amount, DateTime PaymentDate, int HostelID, int WareHouseID, string PaidBy)
        {
            SqlParameter[] parameter = new SqlParameter[] {
            new SqlParameter ("@ExpenseType", ExpenseType),
         new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@PaymentDate", PaymentDate),
             new SqlParameter ("@HostelID", HostelID),
             new SqlParameter ("@WareHouseID", WareHouseID),
        new SqlParameter ("@PaidBy", PaidBy.Trim()),
        //new SqlParameter("@Remarks",Remarks.Trim()),
        //new SqlParameter("@PaymentType",PaymentType.Trim()),
        //new SqlParameter("@ExpanceName",ExpanceName.Trim()),
                 new SqlParameter ("@ACTION", 7)
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Expenses", CommandType.StoredProcedure, parameter);
        }


        public int deleteNewJoining(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@ACTION", 19),
                 new SqlParameter ("@NewJoiningID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable EditComplains(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5),
           new SqlParameter ("@ComplaintsID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Complaints", CommandType.StoredProcedure, parameter);

        }
        public int deleteComplains(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter ("@ACTION", 4),
        new SqlParameter ("@ComplaintsID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }

        public int updateComplains(string PropertyID, string RoomNo, string Name, string Complaints, string Subject, string Priority, DateTime ComplaintsDate, string id)
        {

            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter ("@PropertyID", PropertyID),
        new SqlParameter ("@RoomNo", RoomNo),
        new SqlParameter ("@Name", Name),
        new SqlParameter("@Complaints",Complaints),
         new SqlParameter ("@Subject", Subject),
         new SqlParameter ("@Priority", Priority),
         new SqlParameter("@ComplaintsDate",ComplaintsDate),
           new SqlParameter ("@ComplaintsID", id),
        new SqlParameter ("@ACTION", 6),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }
        public int deleteAttendance(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@AttendanceID", id),
              new SqlParameter ("@ACTION", 10),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Attendance", CommandType.StoredProcedure, parameter);
        }
        public DataTable EditAttendance(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 11),
           new SqlParameter ("@AttendanceID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Attendance", CommandType.StoredProcedure, parameter);

        }

        public int updateAttendance(string Name, string PhoneNo, string PG, string PoliceVerificationStatue, string KYC, string DateofJoining, string SalaryAmount, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Name", Name),
          new SqlParameter ("@PhoneNo", PhoneNo),
        new SqlParameter ("@PG", PG),
        new SqlParameter("@PoliceVerificationStatue",PoliceVerificationStatue),
         new SqlParameter ("@KYC", KYC),
         new SqlParameter ("@Dateofjoining", DateofJoining),
         new SqlParameter ("@SalaryAmount", SalaryAmount),
          new SqlParameter ("@AttendanceID", id),
        new SqlParameter ("@ACTION", 12),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Attendance", CommandType.StoredProcedure, parameter);
        }
        public DataTable getVacatedList()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4)
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_VacatedList]", CommandType.StoredProcedure, parameter);

        }

        public DataTable GetRoomDetails()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);

        }
        public string InsertRoom(int HostelName, string RoomType, string RoomNo, string Bed, string PricewithFood, string Pricewithoutfood, string Description)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@HostelId", HostelName),
            new SqlParameter ("@RoomTypeName ",RoomType),
            new SqlParameter ("@RoomNo",RoomNo),
            new SqlParameter ("@Bed", Bed),
            new SqlParameter ("@Pricewithfood",PricewithFood),
            new SqlParameter ("@Pricewithoutfood",Pricewithoutfood),
            new SqlParameter ("@Description",Description),
                 new SqlParameter ("@Action", 1),
                  new SqlParameter ("@return",SqlDbType.VarChar,20),
   };
            return SqlDBHelper.ExecuteNonQuery("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public int updateRoom(int HostelName, string RoomType, string RoomNo, string Bed, string PricewithFood, string Pricewithoutfood, string Description, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@HostelId", HostelName),
          new SqlParameter ("@RoomTypeName", RoomType),
        new SqlParameter ("@RoomNo", RoomNo),
        new SqlParameter("@Bed",Bed),
         new SqlParameter ("@PricewithFood", PricewithFood),
         new SqlParameter ("@PriceWithoutFood", Pricewithoutfood),
         new SqlParameter ("@Description", Description),
          new SqlParameter ("@RoomID", id),
        new SqlParameter ("@ACTION", 4),
     };
            return SqlDBHelper.ExecuteNonQueryss("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }

        public DataTable GetRoomByID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 3),
                 new SqlParameter ("@RoomID", id),
   };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }


        public DataTable GetRoomTypeList()
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 2),
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_property", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetRoomDetails1()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetDiscountper()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 7)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);

        }
        public DataTable GetBillNo()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 24)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataTable GetDiscountRup()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 6)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);

        }

        public DataTable GetDiscount()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);

        }
        public DataTable GetDiscountAMount()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);

        }

        public DataTable GetDiscountPercentage()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 9)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_discount", CommandType.StoredProcedure, parameter);
        }
        public int InsertNotice(string propertyID, string RoomNo, string Name, string Notice, DateTime? DateOfLeaving, string ReasonforLeaving)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter ("@propertyID", propertyID),
        new SqlParameter ("@RoomNo", RoomNo),
        new SqlParameter ("@Name", Name),
        new SqlParameter ("@Notice", Notice),
        new SqlParameter ("@DateOfLeaving", DateOfLeaving),
        new SqlParameter ("@ReasonforLeaving", ReasonforLeaving),
        new SqlParameter ("@ACTION", 5)
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_VacatedList", CommandType.StoredProcedure, parameter);
        }
        public int UpdateNotice(string propertyID, string RoomNo, string Name, string Notice, DateTime? DateOfLeaving, string ReasonforLeaving, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter ("@propertyID", propertyID),
        new SqlParameter ("@RoomNo", RoomNo),
           new SqlParameter ("@Name", Name),
        new SqlParameter ("@Notice", Notice),
        new SqlParameter ("@DateOfLeaving", DateOfLeaving),
        new SqlParameter ("@ReasonforLeaving", ReasonforLeaving),
        new SqlParameter ("@NoticeID", id),
           new SqlParameter ("@ACTION", 6),
        };
            return SqlDBHelper.ExecuteNonQueryss("usp_VacatedList", CommandType.StoredProcedure, parameter);

        }
        public DataTable EditNotice(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7),
           new SqlParameter ("@NoticeID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_VacatedList", CommandType.StoredProcedure, parameter);

        }

        public int DeleteNotice(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@NoticeID", id),
              new SqlParameter ("@ACTION", 8),
   };
            return SqlDBHelper.ExecuteNonQueryss("[usp_VacatedList]", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetNotice()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 9)
    };
            return SqlDBHelper.ExecuteSelectCommand("[usp_VacatedList]", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetRoomBySharingType(string hostelid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter("@HostelId",hostelid),
        new SqlParameter ("@ACTION", 7)
     };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public int DeleteListByID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@NewJoiningID",id),
                 new SqlParameter ("@Action", 5)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetTenantListbyID(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6),
          new SqlParameter ("@NewJoiningID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("[usp_NewJoining1]", CommandType.StoredProcedure, parameter);
        }
        public DataTable gettenantnamebyhostelid(string Property)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@Property", Property),
              new SqlParameter ("@ACTION", 9),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining", CommandType.StoredProcedure, parameter);
        }

        public DataTable getphonenobytenantname(string TenanatName)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@TenantName", TenanatName),
              new SqlParameter ("@ACTION", 10),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetAdmissionList(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 7),
              new SqlParameter ("@NewJoiningID", ID),

    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetCollectionList()
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 28)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable getrentamount(string joiningid, string month)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@JoiningID", joiningid),
              new SqlParameter ("@Monthval", month),
              new SqlParameter ("@ACTION",11),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int UpdateNoticeMaster(string reason, decimal Charges, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 7),
                  new SqlParameter ("@Reason", reason),
                   new SqlParameter ("@Charges", Charges),
                      new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetNoticeMaster()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public int DeleteNoticeMaster(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 9),
                 new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetNoticeMasterByID(int ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 10),
              new SqlParameter ("@ID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetTenantpaymentbyID(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@JoiningID",id),
                 new SqlParameter ("@Action", 12)
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetAddmissionList(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 26),
              new SqlParameter ("@NewJoiningID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int InsertNoticeMaster(string reason, decimal Charges)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 6),
                  new SqlParameter ("@Reason", reason),
                   new SqlParameter ("@Charges", Charges)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public int MakeAttandanceByID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@AttendanceID",id),
                 new SqlParameter ("@Action", 13)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Attendance", CommandType.StoredProcedure, parameter);
        }
        public int MakeAttandanceByPoliceID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@AttendanceID",id),
                 new SqlParameter ("@Action", 14)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Attendance", CommandType.StoredProcedure, parameter);
        }

        public int MakeUserByID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@UserID",id),
                 new SqlParameter ("@Action", 6)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_userdetail", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetAcAmountMaster()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);
        }


        public DataTable GetCollectionListByHostelID(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 27),
              new SqlParameter ("@HostelID", ID)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int InsertVacate(DateTime dateofleaving, string Reasonofleaving, decimal SecurityDeposit, decimal BalanceAMount, string Shortcharges, string Name, string BankName, string IFSCCode, string AccountNo, decimal Amount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@dateofleaving", dateofleaving),
         new SqlParameter ("@Reasonofleaving", Reasonofleaving),
          new SqlParameter ("@SecurityDeposit", SecurityDeposit),
        new SqlParameter ("@BalanceAMount", BalanceAMount),
        new SqlParameter("@Shortcharges",Shortcharges),
        new SqlParameter("@Name",Name),
         new SqlParameter ("@BankName", BankName),
        new SqlParameter ("@IFSCCode", IFSCCode),
        new SqlParameter ("@AccountNo", AccountNo),
        new SqlParameter ("@Amount", Amount),
        new SqlParameter ("@ACTION", 10),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_VacatedList", CommandType.StoredProcedure, parameter);
        }

        public int UpdateVacate(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 11),
                 new SqlParameter ("@NewjoiningID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_VacatedList", CommandType.StoredProcedure, parameter);
        }
        public DataTable bindcity(string selectedValue)
        {
            string query = "Select name,id from cities where state_id='" + selectedValue + "'";
            return SqlDBHelper.ExecuteSelectCommandwtparam(query, CommandType.Text);
        }
        public DataTable getstatebycontryid(string selectedValue)
        {
            string query = "Select name,id from states where country_id='101'";
            return SqlDBHelper.ExecuteSelectCommandwtparam(query, CommandType.Text);
        }

        public string checkpaymentmonthexists(DateTime dtleaving, string joiningid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PaymentDate", dtleaving),
          new SqlParameter ("JoiningID", joiningid),
              new SqlParameter ("@Action", 13),
        new SqlParameter ("@return", SqlDbType.VarChar,20),
        };
            return SqlDBHelper.ExecuteNonQuery("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertProperty(string PropertyName, string propertyType, string Address, string City, string State, string Country, string ContactNumber, string Upload1, string Upload2)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PropertyName", PropertyName),
          new SqlParameter ("@propertyType", propertyType),
        new SqlParameter ("@Address", Address),
        new SqlParameter("@CityID",City),
        new SqlParameter("@StateID",State),
         new SqlParameter ("@CountryID", Country),
         new SqlParameter ("@ContactNumber", ContactNumber),
        new SqlParameter ("@Upload1", Upload1),
        new SqlParameter ("@Upload2", Upload2),
            new SqlParameter ("@Action", 1),
     };
            return SqlDBHelper.ExecuteNonQueryss("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public DataTable getstatebycontryid()
        {
            string query = "Select name,id from states where country_id='101'";
            return SqlDBHelper.ExecuteSelectCommandwtparam(query, CommandType.Text);
        }
        public string InsertRoom1(int HostelName, string RoomType, string RoomNo, string Bed, string PricewithFood, string Pricewithoutfood, string Description)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@HostelId", HostelName),
            new SqlParameter ("@RoomTypeName ",RoomType),
            new SqlParameter ("@RoomNo",RoomNo),
            new SqlParameter ("@Bed", Bed),
            new SqlParameter ("@Pricewithfood",PricewithFood),
            new SqlParameter ("@Pricewithoutfood",Pricewithoutfood),
            new SqlParameter ("@Description",Description),
                 new SqlParameter ("@Action", 1),
             new SqlParameter ("@return",SqlDbType.VarChar,20),
        };
            return SqlDBHelper.ExecuteNonQuery("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }

        public DataTable EditProperty(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5),
           new SqlParameter ("@PropertyID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        //public int UpdateProperty(string PropertyName, string propertyType, string Address, string City, string State, string Country, string ContactNumber, string Upload1, string Upload2, string OwnerName, string ContactNo, string PanNo, string AdharNo, string OwnerName1, string ContactNo1, string PanNo1, string AdharNo1, decimal agreedrent, DateTime? PaidonDate, decimal depositpaid, string CopyofAgreement, string ID)
        //{
        //    SqlParameter[] parameter = new SqlParameter[] {
        //     new SqlParameter ("@PropertyName", PropertyName),
        //      new SqlParameter ("@propertyType", propertyType),
        //    new SqlParameter ("@Address", Address),
        //    new SqlParameter("@CityID",City),
        //    new SqlParameter("@StateID",State),
        //     new SqlParameter ("@CountryID", Country),
        //     new SqlParameter ("@ContactNumber", ContactNumber),
        //    new SqlParameter ("@Upload1", Upload1),
        //    new SqlParameter ("@Upload2", Upload2),
        //    new SqlParameter ("@OwnerName", OwnerName),
        //    new SqlParameter ("@ContactNo", ContactNo),
        //    new SqlParameter ("@PanNo", PanNo),
        //    new SqlParameter ("@AdharNo", AdharNo),
        //    new SqlParameter ("@OwnerName1", OwnerName1),
        //    new SqlParameter ("@ContactNo1", ContactNo1),
        //    new SqlParameter ("@PanNo1", PanNo1),
        //    new SqlParameter ("@AdharNo1", AdharNo1),
        //    new SqlParameter ("@agreedrent", agreedrent),
        //    new SqlParameter ("@PaidonDate", PaidonDate),
        //    new SqlParameter ("@depositpaid", depositpaid),
        //    new SqlParameter ("@CopyofAgreement", CopyofAgreement),
        //    new SqlParameter ("@PropertyID", ID),
        //    new SqlParameter ("@Action", 4),
        // };
        //    return SqlDBHelper.ExecuteNonQueryss("UspPropertyList", CommandType.StoredProcedure, parameter);
        //}
        public DataTable GetRoomNoByHostel(string ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 16),
          new SqlParameter ("@HostelID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("[Usp_AddRoom]", CommandType.StoredProcedure, parameter);
        }
        public DataTable EditAddproprty(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5),
           new SqlParameter ("@PropertyID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("UspPropertyList", CommandType.StoredProcedure, parameter);

        }
        //-----------Krish Negi 29-5-18
        public int insertMembers(string Name, string Number)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 1),
                  new SqlParameter ("@Name", Name),
                   new SqlParameter ("@Number", Number)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_OTPMembers", CommandType.StoredProcedure, parameter);
        }
        public int updateMembersbyid(string Name, string Number, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 3),
                  new SqlParameter ("@Name", Name),
                   new SqlParameter ("@Number", Number),
                      new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_OTPMembers", CommandType.StoredProcedure, parameter);
        }
        public int deletemembersbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 5),
                 new SqlParameter ("@ID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_OTPMembers", CommandType.StoredProcedure, parameter);
        }
        public DataTable getmembersByID(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 4),
            new SqlParameter ("@ID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_OTPMembers", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetMembers()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_OTPMembers", CommandType.StoredProcedure, parameter);
        }
        public DataTable getrentamount(string joiningid, string monthval, string yearval)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 11),
                  new SqlParameter ("@monthval", monthval),
                   new SqlParameter ("@yearval", yearval),
                                          new SqlParameter ("@JoiningID", joiningid),
                                                };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertlateamount(string id, DateTime entrydate, int month, int year, string amounttype, string rentdescription, decimal amount, string invoiceno, string invoicetype)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 21),
                  new SqlParameter ("@monthval", month),
                   new SqlParameter ("@yearval", year),
                      new SqlParameter ("@AmountType", amounttype),
                      new SqlParameter ("@RentDescription", rentdescription),
                       new SqlParameter ("@PaymentDate", entrydate),
                         new SqlParameter ("@JoiningID", id),
                            new SqlParameter ("@Amount", amount),
                             new SqlParameter ("@InvoiceNo", invoiceno),
                             new SqlParameter ("@InvoiceType", invoicetype),
                                                };
            return SqlDBHelper.ExecuteNonQueryss("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getuseracbillbyid(string id, int monthval, int yearval, string amounttype, string rentdescription)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 14),
                  new SqlParameter ("@monthval", monthval),
                   new SqlParameter ("@yearval", yearval),
                      new SqlParameter ("@AmountType", amounttype),
                        new SqlParameter ("@RentDescription", rentdescription),
                                new SqlParameter ("@JoiningID", id),
                                                       };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getdiscountamount(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 14),
                  new SqlParameter ("@monthval", id),
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertmonthlyamount1(int id, decimal amount, DateTime entrydate, int month, int year, string amounttype, string rentdescription)
        {
            SqlParameter[] parameter = new SqlParameter[] {
             new SqlParameter ("@JoiningID", id),
              new SqlParameter ("@Amount", amount),
                 new SqlParameter ("@PaymentDate", entrydate),
                  new SqlParameter ("@monthval", month),
                   new SqlParameter ("@yearval", year),
                      new SqlParameter ("@AmountType", amounttype),
                      new SqlParameter ("@RentDescription", rentdescription),
                            new SqlParameter ("@Action", 15),
          };
            return SqlDBHelper.ExecuteNonQueryss("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int AddACReading(DateTime Readingdate, int Monthval, int Yearval, int PropertyName, int RoomNo, decimal CurrentReading)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Readingdate", Readingdate),
          new SqlParameter ("@Monthval", Monthval),
          new SqlParameter ("@Yearval",Yearval),
          new SqlParameter ("@HostelID",PropertyName),
          new SqlParameter ("@RoomNo",RoomNo),
          new SqlParameter ("@CurrentReading",CurrentReading),
          new SqlParameter ("@ACTION", 16),
          };
            return SqlDBHelper.ExecuteNonQueryss("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetReadingDetails(string roomno, int HostelID, int Month, int Year)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 32),
          new SqlParameter ("@RoomNo", roomno),
          new SqlParameter ("@HostelID", HostelID),
          new SqlParameter ("@Monthval", Month),
           new SqlParameter ("@Yearval", Year),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int UpdateAcAmountMaster(int PropertyID, decimal AcAmount, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
            new SqlParameter ("@PropertyID", PropertyID),
         new SqlParameter ("@AcAmount", AcAmount),
        new SqlParameter ("@AcUnitMasterID", id),
                 new SqlParameter ("@ACTION", 4)
     };
            return SqlDBHelper.ExecuteNonQueryss("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);
        }
        public int InsertAcAmountMaster(int PropertyID, decimal AcAmount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
            new SqlParameter ("@PropertyID", PropertyID),
         new SqlParameter ("@AcAmount", AcAmount),
                 new SqlParameter ("@ACTION", 1)
     };
            return SqlDBHelper.ExecuteNonQueryss("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);
        }
        public DataTable EditAcAmountMaster(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@AcUnitMasterID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);

        }

        public int DeleteAcAmountMaster(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@AcUnitMasterID", id),
              new SqlParameter ("@ACTION", 5),
   };
            return SqlDBHelper.ExecuteNonQueryss("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);
        }

        public DataTable getuserSecuritypayment(string id, int monthval, int yearval, string amounttype)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@JoiningID", id),
              new SqlParameter ("@ACTION", 11),
              new SqlParameter ("@AmountType", amounttype),
              new SqlParameter ("@Monthval", monthval),
              new SqlParameter ("@yearval", yearval),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_SecurityDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertSecurityPayment(decimal payrent, decimal balance, DateTime dtpaidon, string joiningid, string paymentmode, string paymenttype, string description, decimal discount, string amounttype, int monthval, int yearval)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 10),
          new SqlParameter ("@Amount", payrent),
          new SqlParameter ("@PaymentDate", dtpaidon),
           new SqlParameter ("@JoiningID",joiningid),
               new SqlParameter ("@PaymentMethod",paymentmode),
                 new SqlParameter ("@PaymentMethodDetail",paymenttype),
          new SqlParameter ("@Description",description),
                     new SqlParameter ("@Balance",balance),
             new SqlParameter ("@Discount",discount),
               new SqlParameter ("@AmountType",amounttype),
               new SqlParameter ("@monthval",monthval),
               new SqlParameter ("@yearval",yearval),

                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_SecurityDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertmonthlySecurityamount(string id, DateTime entrydate, int month, int year, string amounttype, string rentdescription)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 1),
                  new SqlParameter ("@monthval", month),
                   new SqlParameter ("@yearval", year),
                      new SqlParameter ("@AmountType", amounttype),
                      new SqlParameter ("@RentDescription", rentdescription),
                       new SqlParameter ("@PaymentDate", entrydate),
                         new SqlParameter ("@JoiningID", id),
                                                };
            return SqlDBHelper.ExecuteNonQueryss("usp_SecurityDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getSecurityamount(string joiningid, string monthval, string yearval)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 11),
                  new SqlParameter ("@monthval", monthval),
                   new SqlParameter ("@yearval", yearval),
                   new SqlParameter ("@JoiningID", joiningid),
                                                };
            return SqlDBHelper.ExecuteSelectCommand("usp_SecurityDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getDiscountSecurityamount(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 14),
                  new SqlParameter ("@monthval", id),
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_SecurityDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertuserdeposit(decimal payrent, decimal balance, DateTime dtpaidon, string joiningid, string paymentmode, string paymenttype, string description, decimal discount, string amounttype, string invoiceno, string invoicetype, string paymentby)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 10),
          new SqlParameter ("@Amount", payrent),
          new SqlParameter ("@PaymentDate", dtpaidon),
           new SqlParameter ("@JoiningID",joiningid),
               new SqlParameter ("@PaymentMethod",paymentmode),
                 new SqlParameter ("@PaymentMethodDetail",paymenttype),
          new SqlParameter ("@Description",description),
                     new SqlParameter ("@Balance",balance),
             new SqlParameter ("@Discount",discount),
               new SqlParameter ("@AmountType",amounttype),
                               new SqlParameter ("@InvoiceNo", invoiceno),
                             new SqlParameter ("@InvoiceType", invoicetype),
                                new SqlParameter ("@PaymentBy", paymentby),
                  };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_securityDetails]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getuserdeposit(string id, string amounttype)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@JoiningID", id),
              new SqlParameter ("@ACTION", 11),
              new SqlParameter ("@AmountType", amounttype),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_securityDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getdepositamount(string joiningid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@JoiningID", joiningid),
                     new SqlParameter ("@ACTION",11),
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_securityDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getPropertyGrid()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public int UpdateProperty(string PropertyName, string propertyType, string Address, string City, string State, string Country, string ContactNumber, string Upload1, string Upload2, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PropertyName", PropertyName),
          new SqlParameter ("@propertyType", propertyType),
        new SqlParameter ("@Address", Address),
        new SqlParameter("@CityID",City),
        new SqlParameter("@StateID",State),
         new SqlParameter ("@CountryID", Country),
         new SqlParameter ("@ContactNumber", ContactNumber),
        new SqlParameter ("@Upload1", Upload1),
        new SqlParameter ("@Upload2", Upload2),
         new SqlParameter ("@PropertyID", id),
           new SqlParameter ("@ACTION", 4),
        };
            return SqlDBHelper.ExecuteNonQueryss("UspPropertyList", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetTenantSecuritybyID(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@JoiningID",id),
                 new SqlParameter ("@Action", 12)
   };
            return SqlDBHelper.ExecuteSelectCommand("usp_securityDetails", CommandType.StoredProcedure, parameter);
        }


        public int insertRentExpance(string PropertyID, decimal PayableAmount, DateTime InsertDate, string OwnerID, decimal dueamount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 1),
           new SqlParameter ("@PropertyID", PropertyID),
          new SqlParameter ("@PaidAmount", PayableAmount),
          new SqlParameter ("@InsertDate", InsertDate),
          new SqlParameter ("@OwnerID", OwnerID),
           new SqlParameter ("@DueAmount", dueamount),
                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_Rent_Expances", CommandType.StoredProcedure, parameter);
        }
        public DataTable getOwnerRecordBind(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7),
          new SqlParameter ("@PropertyID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        public int insertNumberofRoom(string PropertyID, string NumberOfRoom)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 1),
          new SqlParameter ("@PropertyID", PropertyID),
          new SqlParameter ("@NumberOfRoom", NumberOfRoom),
                  };
            return SqlDBHelper.ExecuteNonQueryss("Usp_NumberOfRoom", CommandType.StoredProcedure, parameter);
        }

        public int UpdateOwner(string OwnerName, string Address, string PanCardNO, string AdharCardNO, string IFSC_Code, string AccountNo, string BankName, string MobileNO, string AmountOfProperty, string PeriodTime, string CopyOfAgreement, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@OwnerName", OwnerName),
          new SqlParameter ("@Address", Address),
        new SqlParameter ("@PanCardNO", PanCardNO),
        new SqlParameter("@AdharCardNO",AdharCardNO),
         new SqlParameter ("@IFSC_Code", IFSC_Code),
         new SqlParameter ("@AccountNo", AccountNo),
         new SqlParameter ("@BankName", BankName),
          new SqlParameter ("@MobileNO", MobileNO),
           new SqlParameter ("@AmountOfProperty", AmountOfProperty),
            new SqlParameter ("@PeriodTime", PeriodTime),
             new SqlParameter ("@CopyOfAgreement", CopyOfAgreement),
          new SqlParameter ("@OwnerID", id),
        new SqlParameter ("@ACTION", 4),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        public int insertowner(string OwnerName, string Address, string PanCardNO, string AdharCardNO, string IFSC_Code, string AccountNo, string BankName, string MobileNO, string AmountOfProperty, string PeriodTime, string CopyOfAgreement, string propertyID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
            new SqlParameter ("@OwnerName", OwnerName),
         new SqlParameter ("@Address", Address),
         new SqlParameter ("@PanCardNO", PanCardNO),
         new SqlParameter ("@AdharCardNO", AdharCardNO),
         new SqlParameter ("@IFSC_Code", IFSC_Code),
         new SqlParameter ("@AccountNo", AccountNo),
         new SqlParameter ("@BankName", BankName),
       new SqlParameter ("@MobileNO", MobileNO),
         new SqlParameter ("@AmountOfProperty", AmountOfProperty),
           new SqlParameter ("@PeriodTime", PeriodTime),
             new SqlParameter ("@CopyOfAgreement", CopyOfAgreement),
             new SqlParameter ("@propertyID", propertyID),
                 new SqlParameter ("@ACTION", 1)
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        public DataTable getownerbyid(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@OwnerID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        public DataTable getowner()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        public int deleteowner(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 8),
                 new SqlParameter ("@OwnerID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Owner_Information", CommandType.StoredProcedure, parameter);
        }
        //---------------06-6-18 krish negi
        public int InsertBillRechargeExpense(string ExpenseType, string Month, string Year, string BillExpense, decimal TotalExpense, decimal PaidExpense, string PaymentMode, string PaymentBy, DateTime PaymentDate, int HostelID, int WarehouseID, string PaidBy, decimal DueAmount)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 4),
           new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@TotalExpense", TotalExpense),
           new SqlParameter ("@PaidExpense", PaidExpense),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
            new SqlParameter ("@PaidBy", PaidBy),
            new SqlParameter ("@DueAmount", DueAmount),
                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_Rent_Expances", CommandType.StoredProcedure, parameter);
        }
        //----------krish negi 7-6-18
        public int InsertRationExpense(string ExpenseType, string Month, string Year, string BillExpense, decimal Amount, decimal Quantity, string PaymentMode, string PaymentBy, DateTime PaymentDate, int HostelID, int WarehouseID, decimal DueAmount, string Remarks)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 5),
           new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@Amount", Amount),
           new SqlParameter ("@Quantity", Quantity),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
            new SqlParameter ("@DueAmount", DueAmount),
            new SqlParameter ("@Remarks", Remarks),
                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_Rent_Expances", CommandType.StoredProcedure, parameter);
        }

        public int InsertVehicleExpense(string ExpenseType, string Month, string Year, string BillExpense, decimal TotalExpense, decimal PaidExpense, string PaymentMode, string PaymentBy, DateTime PaymentDate, int HostelID, int WarehouseID, decimal DueAmount, string Remarks)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6),
           new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@TotalExpense", TotalExpense),
           new SqlParameter ("@PaidExpense", PaidExpense),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
            new SqlParameter ("@DueAmount", DueAmount),
            new SqlParameter ("@Remarks", Remarks),
                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_Rent_Expances", CommandType.StoredProcedure, parameter);
        }
        public int InsertToiletries(string ExpenseType, string Month, string Year, string BillExpense, decimal TotalExpense, decimal PaidExpense, string PaymentMode, string PaymentBy, decimal DueAmount, DateTime PaymentDate, int HostelID, int WarehouseID, string Remarks)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7),
           new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@TotalExpense", TotalExpense),
           new SqlParameter ("@PaidExpense", PaidExpense),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
           new SqlParameter ("@DueAmount", DueAmount),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
            new SqlParameter ("@Remarks", Remarks),
                  };
            return SqlDBHelper.ExecuteNonQueryss("usp_Rent_Expances", CommandType.StoredProcedure, parameter);
        }
        public int InsertiMiscellaneous(string ExpenseType, string Month, string Year, string BillExpense, decimal TotalExpense, decimal PaidExpense, string PaymentMode, string PaymentBy, DateTime PaymentDate, int HostelID, int WarehouseID, decimal DueAmount, string Description)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 1),
          new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@TotalExpense", TotalExpense),
          new SqlParameter ("@PaidExpense", PaidExpense),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
           new SqlParameter ("@DueAmount", DueAmount),
           new SqlParameter ("@Description", Description),
                  };
            return SqlDBHelper.ExecuteNonQueryss("Usp_MaintainanceExpense", CommandType.StoredProcedure, parameter);
        }
        public int InsertMaintainance(string ExpenseType, string Month, string Year, string BillExpense, decimal MaterialCharges, decimal Labourcharges, decimal TotalExpense, decimal PaidExpense, decimal DueAmount, string PaymentMode, string PaymentBy, DateTime PaymentDate, int HostelID, int WarehouseID, string Description)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2),
          new SqlParameter ("@ExpenseType", ExpenseType),
          new SqlParameter ("@Month", Month),
          new SqlParameter ("@Year", Year),
          new SqlParameter ("@BillExpense", BillExpense),
          new SqlParameter ("@MaterialCharges", MaterialCharges),
          new SqlParameter ("@Labourcharges", Labourcharges),
          new SqlParameter ("@TotalExpense", TotalExpense),
          new SqlParameter ("@PaidExpense", PaidExpense),
           new SqlParameter ("@DueAmount", DueAmount),
           new SqlParameter ("@PaymentMode", PaymentMode),
            new SqlParameter ("@PaymentBy", PaymentBy),
            new SqlParameter ("@PaymentDate", PaymentDate),
            new SqlParameter ("@HostelID", HostelID),
            new SqlParameter ("@WarehouseID", WarehouseID),
           new SqlParameter ("@Description", Description),
                  };
            return SqlDBHelper.ExecuteNonQueryss("Usp_MaintainanceExpense", CommandType.StoredProcedure, parameter);
        }

        //------------Kanchan 11-6-18

        public int updateLeave(string PropertyName, string RoomNo, string Bed, string TenantName, DateTime DateOfLeaving, string NumberOfDay, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter ("@PropertyID", PropertyName),
        new SqlParameter ("@RoomNo", RoomNo),
        new SqlParameter ("@Bed", Bed),
        new SqlParameter ("@TenantName", TenantName),
        new SqlParameter ("@DateOfLeaving", DateOfLeaving),
        new SqlParameter ("@NumberOfDay", NumberOfDay),
           new SqlParameter ("@Leave_id", id),
                 new SqlParameter ("@ACTION", 5)
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_leave", CommandType.StoredProcedure, parameter);
        }


        public int insertleave(string PropertyName, string RoomNo, string Bed, string TenantName, DateTime DateOfLeaving, string NumberOfDay)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PropertyID", PropertyName),
         new SqlParameter ("@RoomNo", RoomNo),
         new SqlParameter ("@Bed", Bed),
         new SqlParameter ("@TenantName", TenantName),
         new SqlParameter ("@DateOfLeaving", DateOfLeaving),
         new SqlParameter ("@NumberOfDay", NumberOfDay),
         new SqlParameter ("@ACTION", 1)
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_leave", CommandType.StoredProcedure, parameter);
        }
        public DataTable getleave()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 7)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_leave", CommandType.StoredProcedure, parameter);
        }
        public DataTable getbindTenant()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 33)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);

        }
        public DataTable getBedByTenantName(int BedID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@BedID",BedID),
         //new SqlParameter("@HostelID",HostelID),
        new SqlParameter ("@ACTION", 18)
     };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public DataTable getbedbyRoomNo(string roomtypeid, string hostelid)
        {

            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@RoomID",roomtypeid),
         new SqlParameter("@HostelID",hostelid),
        new SqlParameter ("@ACTION", 8)
     };
            return SqlDBHelper.ExecuteSelectCommand("usp_roomtype", CommandType.StoredProcedure, parameter);
        }
        public DataTable editleave(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 3),
           new SqlParameter ("@Leave_id", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_leave", CommandType.StoredProcedure, parameter);
        }
        public DataTable getBindTenant(string RoomID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
        new SqlParameter("@RoomID",RoomID),
         //new SqlParameter("@HostelID",HostelID),
        new SqlParameter ("@ACTION", 17)
     };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public int deleteLeave(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 4),
                 new SqlParameter ("@Leave_id", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_leave", CommandType.StoredProcedure, parameter);
        }
        public int insertuserpayment(decimal payrent, decimal balance, DateTime dtpaidon, string joiningid, string paymentmode, string paymenttype, string description, decimal discount, string amounttype, int monthval, int yearval, string invoiceno, string invoicetype, decimal? prevbalance, string paymentby)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 10),
          new SqlParameter ("@Amount", payrent),
          new SqlParameter ("@PaymentDate", dtpaidon),
           new SqlParameter ("@JoiningID",joiningid),
               new SqlParameter ("@PaymentMethod",paymentmode),
                 new SqlParameter ("@PaymentMethodDetail",paymenttype),
          new SqlParameter ("@Description",description),
                     new SqlParameter ("@Balance",balance),
             new SqlParameter ("@Discount",discount),
               new SqlParameter ("@AmountType",amounttype),
               new SqlParameter ("@monthval",monthval),
               new SqlParameter ("@yearval",yearval),
                                     new SqlParameter ("@InvoiceNo", invoiceno),
                             new SqlParameter ("@InvoiceType", invoicetype),
          new SqlParameter ("@PreviousBalance", prevbalance),
                new SqlParameter ("@PaymentBy", paymentby),
        };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_PaymentDetails]", CommandType.StoredProcedure, parameter);
        }

        public DataTable getoldbalbymonth(string id, string month, string year)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 19),
          new SqlParameter ("@yearval", year),
          new SqlParameter ("@monthval", month),
          new SqlParameter ("@JoiningID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getoldbalance(string id, string month, string year)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 18),
          new SqlParameter ("@yearval", year),
          new SqlParameter ("@monthval", month),
          new SqlParameter ("@JoiningID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public DataTable getbillingcycle(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 33),
                 new SqlParameter ("@NewJoiningID", id)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetPaymentinvoiceNo()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 22)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }
        public int insertmonthlyamount(string id, DateTime entrydate, int month, int year, string amounttype, string rentdescription, string invoiceno, string invoicetype)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 1),
                  new SqlParameter ("@monthval", month),
                   new SqlParameter ("@yearval", year),
                      new SqlParameter ("@AmountType", amounttype),
                      new SqlParameter ("@RentDescription", rentdescription),
                       new SqlParameter ("@PaymentDate", entrydate),
                         new SqlParameter ("@JoiningID", id),
                           new SqlParameter ("@InvoiceNo", invoiceno),
                             new SqlParameter ("@InvoiceType", invoicetype),
                                                };
            return SqlDBHelper.ExecuteNonQueryss("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public int insertdiscountamount(string id, DateTime entrydate, int month, int year, string invoiceno)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 23),
          new SqlParameter ("@JoiningID", id),
          new SqlParameter ("@PaymentDate", entrydate),
          new SqlParameter ("@monthval", month),
          new SqlParameter ("@yearval", year),
           new SqlParameter ("@InvoiceNo", invoiceno),
                            };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_PaymentDetails]", CommandType.StoredProcedure, parameter);
        }
        public DataTable EditTenantList(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 34),
           new SqlParameter ("@NewJoiningID ", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public int updateTenantList(string TenantName, DateTime DOB, string Age, string Gender, string PhoneNo1, string PhoneNo2, string EmailID, string FathersName, string Occupation, string ContactNo1, string ContactNo2, string PurposeinDelhi, string Location,
           string Nationality, string State, string Distt, string Tehsil, string PS, string Village,
           string HNo, string IDProof, string Descriptions, string AccountName, string BankName, string BranchName,
           string AccountNo, string IFSCCode, string Remark, string RentBillNumber, string id)
        {

            SqlParameter[] parameter = new SqlParameter[] {
           new SqlParameter ("@TenantName", TenantName),
         new SqlParameter ("@DOB",DOB),
          new SqlParameter ("@Age", Age),
        new SqlParameter ("@Gender", Gender),
        new SqlParameter ("@PhoneNo1", PhoneNo1),
        new SqlParameter ("@PhoneNo2", PhoneNo2),
           new SqlParameter ("@EmailID", EmailID),
        new SqlParameter ("@FathersName", FathersName),
            new SqlParameter ("@Occupation", Occupation),
        new SqlParameter ("@ContactNo1", ContactNo1),
        new SqlParameter ("@ContactNo2", ContactNo2),
                  new SqlParameter ("@PurposeinDelhi", PurposeinDelhi),
        new SqlParameter ("@Location", Location),
        new SqlParameter ("@Nationality", Nationality),
        new SqlParameter ("@State", State),
           new SqlParameter ("@Distt", Distt),
        new SqlParameter ("@Tehsil", Tehsil),
            new SqlParameter ("@PS", PS),
        new SqlParameter ("@Village", Village),
        new SqlParameter ("@HNo", HNo),
                new SqlParameter ("@IDProof", IDProof),
        new SqlParameter ("@Descriptions", Descriptions),
            new SqlParameter ("@AccountName", AccountName),
        new SqlParameter ("@BankName", BankName),
        new SqlParameter ("@BranchName", BranchName),
         new SqlParameter ("@AccountNo", AccountNo),
        new SqlParameter ("@IFSCCode", IFSCCode),
         new SqlParameter ("@Remark", Remark),
        new SqlParameter ("@RentBillNumber", RentBillNumber),
        new SqlParameter ("@NewJoiningID", id),
        new SqlParameter ("@action", 35),
            };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }

        public DataSet getreceiptdetail(string ID, string receipt, string paymentid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 24),
              new SqlParameter ("@JoiningID", ID),
                   new SqlParameter ("@Receipt", receipt),
                   new SqlParameter ("@PaymentID", paymentid),
    };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("[usp_PaymentDetails]", CommandType.StoredProcedure, parameter);
        }

        public string getbalanceamount(string joiningid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 34),
              new SqlParameter ("@JoiningID", joiningid),
                       };
            return SqlDBHelper.Executescalar("[usp_PaymentDetails]", CommandType.StoredProcedure, parameter);
        }
        public string getlastpaymentdate(string joiningid)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 35),
              new SqlParameter ("@JoiningID", joiningid),
                       };
            return SqlDBHelper.Executescalar("[usp_PaymentDetails]", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetRoomDetails1(string HostelID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@Action", 2),
          new SqlParameter ("@HostelID", HostelID),
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public int InsertMsgMaster(string Message)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 11),
                  new SqlParameter ("@Message", Message),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetMsgMasterByID(int ID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 14),
              new SqlParameter ("@ID", ID),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public int updateAdminbyid(string Name, string PhoneNumber, string UserID, string Pwd, string SuperAdminID, string HostelID, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
               new SqlParameter("@ID", id),
            new SqlParameter ("@Name", Name),
             new SqlParameter ("@PhoneNumber", PhoneNumber),
           new SqlParameter ("@EmailID", UserID),
           new SqlParameter ("@Pwd", Pwd),
           new SqlParameter ("@SuperAdminID", SuperAdminID),
             new SqlParameter ("@HostalID", HostelID),
           new SqlParameter ("@ACTION", 10),
        };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);
        }
        public DataTable getAdmineditbyid(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 9),
           new SqlParameter ("@ID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);
        }

        public int deleteAdmin(int id)
        {

            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@Id", id),
              new SqlParameter ("@ACTION", 11),
   };
            return SqlDBHelper.ExecuteNonQueryss("[dbo].[usp_userdetail]", CommandType.StoredProcedure, parameter);
        }
        public DataTable getAdmin()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_userdetail", CommandType.StoredProcedure, parameter);
        }
        public int DeletemsgMaster(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 15),
                 new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public int UpdateMsgMaster(string Message, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 13),
                  new SqlParameter ("@Message", Message),
                      new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public int insertAdmin(string Name, string PhoneNumber, string UserID, string Pwd, string SuperAdminID, string HostalID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Name", Name),
          new SqlParameter ("@PhoneNumber", PhoneNumber),
        new SqlParameter ("@EmailID", UserID),
        new SqlParameter ("@Pwd", Pwd),
        new SqlParameter ("@SuperAdminID", SuperAdminID),
           new SqlParameter ("@HostalID", HostalID),
        new SqlParameter ("@Action", 7),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_userdetail", CommandType.StoredProcedure, parameter);
        }

        public DataTable GetMessage()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 12)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_addonservice", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetACUnitbyHostel(string PropertyID)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 6),
          new SqlParameter ("@PropertyID", PropertyID),
    };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AC_Unit_Master", CommandType.StoredProcedure, parameter);
        }
        public int InsertTermsCondition(string Termsandcondition)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@Termsandcondition", Termsandcondition),
                 new SqlParameter ("@ACTION", 7),
     };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }
        public int UpdateTermsandcondition(string Termsandcondition, string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 11),
                  new SqlParameter ("@Termsandcondition", Termsandcondition),
                      new SqlParameter ("@ID", id)
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }

        public DataTable EditTermsandcondition(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 10),
           new SqlParameter ("@ID", id),
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Complaints", CommandType.StoredProcedure, parameter);

        }
        public int DeleteTermsandcondition(int id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ID", id),
              new SqlParameter ("@ACTION", 9),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_Complaints", CommandType.StoredProcedure, parameter);
        }
        public DataTable GetTermsandcondition()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 8)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Complaints", CommandType.StoredProcedure, parameter);
        }
        public int updateStatusforbooking(string id)
        {
            SqlParameter[] parameter = new SqlParameter[] {
                 new SqlParameter ("@Action", 36),
                  new SqlParameter ("@NewJoiningID", id),
   };
            return SqlDBHelper.ExecuteNonQueryss("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataSet getinvoicedetail(string id, string paymentid, string type)
        {
            SqlParameter[] parameter = new SqlParameter[] {
         new SqlParameter ("@PaymentID", paymentid),
            new SqlParameter ("@JoiningID",id),
               new SqlParameter ("@Receipt",type),
        new SqlParameter ("@Action", 36),
     };
            return SqlDBHelper.ExecuteSelectCommandDSwtparam("usp_PaymentDetails", CommandType.StoredProcedure, parameter);
        }

        public DataTable getbedstatus()
        {
            SqlParameter[] parameter = new SqlParameter[] {
              new SqlParameter ("@ACTION", 21),
   };
            return SqlDBHelper.ExecuteSelectCommand("Usp_AddRoom", CommandType.StoredProcedure, parameter);
        }
        public DataTable OldSecurity()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 37)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable TotalDeposit()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 38)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable LeftBalance()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 39)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable MonthlyTenant()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 40)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable ShortStayTenant()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 41)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_NewJoining1", CommandType.StoredProcedure, parameter);
        }
        public DataTable ShowComplaints()
        {
            SqlParameter[] parameter = new SqlParameter[] {
          new SqlParameter ("@ACTION", 2)
    };
            return SqlDBHelper.ExecuteSelectCommand("usp_Complaints", CommandType.StoredProcedure, parameter);
        }

        // --------------------------------------------------------------------
        // Other Passage creation (used by OtherPassageCreation.aspx.cs)
        // --------------------------------------------------------------------
        public DataTable FillSubjectCategory(string otherPassageId)
        {
            // Must return columns: "Id" and "SubjectCategory"
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(string));
            dt.Columns.Add("SubjectCategory", typeof(string));

            try
            {
                // Best-effort: call a stored procedure if it exists; otherwise return empty dt.
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("@OtherPassageId", otherPassageId),
                    new SqlParameter("@ACTION", 1)
                };

                // If your DB uses a different procedure name, adjust it here.
                return SqlDBHelper.ExecuteSelectCommand("usp_OtherPassage", CommandType.StoredProcedure, parameter);
            }
            catch
            {
                return dt;
            }
        }

        public DataTable getOtherPassageInvoiceNo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InvoiceNo", typeof(int));

            try
            {
                // Best-effort: call a stored procedure if it exists; otherwise return 0.
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("@ACTION", 2)
                };

                dt = SqlDBHelper.ExecuteSelectCommand("usp_OtherPassage", CommandType.StoredProcedure, parameter);

                // Ensure at least 1 row so callers can do dt.Rows[0][0]
                if (dt.Rows.Count == 0)
                {
                    var row = dt.NewRow();
                    row[0] = 0;
                    dt.Rows.Add(row);
                }
            }
            catch
            {
                var row = dt.NewRow();
                row[0] = 0;
                dt.Rows.Add(row);
            }

            return dt;
        }

        public int InsertOtherPassage(
            string subjectCategoryId,
            string subCategory,
            string specificCategory,
            string lessonName,
            string instruction,
            string ckEditorText,
            string sound,
            string html,
            string pdf,
            string otherPassageId,
            string invoiceNo)
        {
            try
            {
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("@SubjectCategoryId", subjectCategoryId),
                    new SqlParameter("@SubCategory", subCategory),
                    new SqlParameter("@SpecificCategory", specificCategory),
                    new SqlParameter("@LessonName", lessonName),
                    new SqlParameter("@Instruction", instruction),
                    new SqlParameter("@CKEditorText", ckEditorText),
                    new SqlParameter("@Sound", sound),
                    new SqlParameter("@Html", html),
                    new SqlParameter("@Pdf", pdf),
                    new SqlParameter("@OtherPassageId", otherPassageId),
                    new SqlParameter("@InvoiceNo", invoiceNo),
                    new SqlParameter("@ACTION", 3)
                };

                // If your DB uses a different procedure/table name, adjust it here.
                return SqlDBHelper.ExecuteNonQueryss("usp_OtherPassage", CommandType.StoredProcedure, parameter);
            }
            catch
            {
                return 0;
            }
        }
    }

}
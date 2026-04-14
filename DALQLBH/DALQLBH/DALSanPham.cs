using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using DTOQLBH;

namespace DALQLBH
{
    public class DALSanPham : DBconnect
    {
        public DataTable loadSanPham()
        {
            try
            {
                conn.Open();

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("select * from SanPham", conn);
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
           
        }
        public bool insertSanPham(DTOSanPham dTOSanPham)
        {
            conn.Open();
            string strSQL = "insert into SanPham(MaSP, TenSP, DVTinh, DonGia, MaLoai)"
                + "value (@MaSP, @TenSP, @DVTinh, @DonGia, @MaLoai)";
            SqlCommand cmd = new SqlCommand(strSQL, conn);
            cmd.Parameters.AddWithValue("@MaSP", dTOSanPham.MaSP);
            cmd.Parameters.AddWithValue("@TenSP", dTOSanPham.TenSP);
            cmd.Parameters.AddWithValue("@DVTinh", dTOSanPham.DVTinh);
            cmd.Parameters.AddWithValue("@DonGia", dTOSanPham.DonGia);
            cmd.Parameters.AddWithValue("@MaLoai", dTOSanPham.MaLoai);

            try
            {
                if (cmd.ExecuteNonQuery()==1)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conn.Close();
               
            }

        }
    }
}

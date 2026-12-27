using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public class ColumnInfo
    {
        public string Name; public string DataType; public bool Nullable; public bool IsPrimaryKey; public int MaxLength; public byte Precision; public byte Scale;
        public bool IsText => new[]{"varchar","nvarchar","char","nchar"}.Contains(DataType);
        public bool IsDate => DataType=="date" || DataType.StartsWith("datetime");
        public bool IsNumber => new[]{"int","bigint","smallint","tinyint","decimal","numeric","money","float","real"}.Contains(DataType);
        public bool IsBool => DataType=="bit";
    }
    public static class TableSchema
    {
        public static List<ColumnInfo> Get(string table)
        {
            var sql=@"SELECT c.COLUMN_NAME,c.DATA_TYPE,c.IS_NULLABLE,c.CHARACTER_MAXIMUM_LENGTH,c.NUMERIC_PRECISION,c.NUMERIC_SCALE,
                             CASE WHEN k.COLUMN_NAME IS NULL THEN 0 ELSE 1 END AS IsPK
                      FROM INFORMATION_SCHEMA.COLUMNS c
                      LEFT JOIN (SELECT ku.TABLE_NAME,ku.COLUMN_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                                 JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku ON tc.CONSTRAINT_NAME=ku.CONSTRAINT_NAME AND tc.TABLE_NAME=ku.TABLE_NAME
                                 WHERE tc.CONSTRAINT_TYPE='PRIMARY KEY') k ON k.TABLE_NAME=c.TABLE_NAME AND k.COLUMN_NAME=c.COLUMN_NAME
                      WHERE c.TABLE_NAME=@t ORDER BY c.ORDINAL_POSITION";
            var dt=Db.Query(sql,new SqlParameter("@t",table)); var list=new List<ColumnInfo>();
            foreach(DataRow r in dt.Rows) list.Add(new ColumnInfo{ Name=r["COLUMN_NAME"].ToString(), DataType=r["DATA_TYPE"].ToString(), Nullable=r["IS_NULLABLE"].ToString()=="YES", IsPrimaryKey=Convert.ToInt32(r["IsPK"])==1, MaxLength=r["CHARACTER_MAXIMUM_LENGTH"]==DBNull.Value?0:Convert.ToInt32(r["CHARACTER_MAXIMUM_LENGTH"]), Precision=r["NUMERIC_PRECISION"]==DBNull.Value?(byte)0:Convert.ToByte(r["NUMERIC_PRECISION"]), Scale=r["NUMERIC_SCALE"]==DBNull.Value?(byte)0:Convert.ToByte(r["NUMERIC_SCALE"])});
            return list;
        }
    }
}

using System;
using Microsoft.Data.Sqlite;
class Q { public static void Main() {
 var con = new SqliteConnection("Data Source=hognetwork.db"); con.Open();
 using(var cmd = con.CreateCommand()) {
 cmd.CommandText = "SELECT Id, UserName, Email, NormalizedEmail FROM AspNetUsers";
 using(var r = cmd.ExecuteReader()) { while(r.Read()) Console.WriteLine($"USER|{r[0]}|{r[1]}|{r[2]}|{r[3]}"); }
 }
 using(var cmd = con.CreateCommand()) {
 cmd.CommandText = "SELECT RoleId, UserId FROM AspNetUserRoles";
 using(var r = cmd.ExecuteReader()) { while(r.Read()) Console.WriteLine($"USERROLE|{r[0]}|{r[1]}"); }
 }
 using(var cmd = con.CreateCommand()) {
 cmd.CommandText = "SELECT Id, Name, NormalizedName FROM AspNetRoles";
 using(var r = cmd.ExecuteReader()) { while(r.Read()) Console.WriteLine($"ROLE|{r[0]}|{r[1]}|{r[2]}"); }
 }
 using(var cmd = con.CreateCommand()) {
 cmd.CommandText = "SELECT Id, SiteName, LogoUrl, WifiConnectUrl, ContactEmail, WhatsAppPhone, BankName, AccountNumber, AccountName, ManualNotificationText, Oc300ControllerUrl, Oc300ClientId, Oc300TokenEndpoint, PaystackPublicKey, PaystackSecretKey, PaystackWebhookSecret FROM AdminSettings";
 using(var r = cmd.ExecuteReader()) {
 while(r.Read()) {
 Console.WriteLine($"SETTINGS|{r[0]}|{r[1]}|{r[2]}|{r[3]}|{r[4]}|{r[5]}|{r[6]}|{r[7]}|{r[8]}|{r[9]}|{r[10]}|{r[11]}|{r[12]}|{r[13]}|{r[14]}|{r[15]}"); }
 }
 }
 con.Close();
}
}

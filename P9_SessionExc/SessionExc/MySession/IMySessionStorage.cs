namespace SessionExc.MySession
{
    public interface IMySessionStorage
    {
        ISession Create(); //tạo mới session
        ISession Get(string id); //lấy session dựa theo ID, nếu không có thì sẽ tạo mới session với id mới
        //vì id cũ có thể bị hết hạn hoặc là được gửi từ client độc hại
    }
}

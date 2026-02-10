namespace ComponentApp.Web.Infrastructure
{
    public static class SessionExtensions
    {
       
        public static int GetUserId(this ISession session)
        {
            var id = session.GetInt32(SessionKeys.UserId);
            if (id.HasValue && id.Value > 0) return id.Value;

            var legacy = session.GetInt32(SessionKeys.KullaniciId);
            if (legacy.HasValue && legacy.Value > 0) return legacy.Value;

            return 0;
        }
      
        public static void SetUserId(this ISession session, int userId)
        {
            session.SetInt32(SessionKeys.UserId, userId);
            session.SetInt32(SessionKeys.KullaniciId, userId); // legacy compatibility
        }

        public static string GetRole(this ISession session) =>
            session.GetString(SessionKeys.Rol) ?? "";
    }

}

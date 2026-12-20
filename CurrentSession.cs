using GymManagementSystem.Models;

namespace GymManagementSystem
{
    // Holds the active user session in memory across forms until logout
    public static class CurrentSession
    {
        // Currently authenticated user; null when signed out
        public static User CurrentUser { get; set; }
        
        // Reset session state on logout
        // so role checks don't persist
        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}

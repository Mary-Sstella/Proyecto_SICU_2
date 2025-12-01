using System;

namespace ENTITY
{
    public static class TurneroHub
    {
        public static event EventHandler TurneroActualizado;

        public static void NotificarActualizacionTurnero()
        {
            try
            {
                TurneroActualizado?.Invoke(null, EventArgs.Empty);

                System.Diagnostics.Debug.WriteLine($"✅ Señal enviada: {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al notificar: {ex.Message}");
            }
        }
    }
}
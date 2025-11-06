using Microsoft.Data.SqlClient;
using odm_api.Models;

namespace odm_api.Repositories
{
    public interface IMouvementStockRepository
    {
        // Note: UpdateMouvement a été supprimé intentionnellement
        // car un mouvement de stock ne doit pas être modifié (logique métier).

        void AddMouvementTransactionnel(MouvementStock mouvement, SqlConnection conn, SqlTransaction tran);
    }
}


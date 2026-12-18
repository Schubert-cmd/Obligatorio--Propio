namespace Obligatorio.Dominio
{
    public class Cliente
    {
        private int aId;
        private string aNombre;
        private string aApellido;
        private string aDireccion;
        private string aTelefono;
        private string aEmail;
        private string aDocumento;

        public int Id { get { return aId; } set { aId = value; } }
        public string Nombre { get { return aNombre; } set { aNombre = value; } }
        public string Apellido { get { return aApellido; } set { aApellido = value; } }
        public string Direccion { get { return aDireccion; } set { aDireccion = value; } }
        public string Telefono { get { return aTelefono; } set { aTelefono = value; } }
        public string Email { get { return aEmail; } set { aEmail = value; } }
        public string Documento { get { return aDocumento; } set { aDocumento = value; } }



        public Cliente() { } 
        public Cliente(int pId, string pNombre, string pApellido, string pDireccion, string pTelefono, string pEmail, string pDocumento)
        {
            aId = pId;
            aNombre = pNombre;
            aApellido = pApellido;
            aDireccion = pDireccion;
            aTelefono = pTelefono;
            aEmail = pEmail;
            aDocumento = pDocumento;
        }
    }
}

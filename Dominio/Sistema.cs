
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Sistema
    {
        private List<Empleado> _empleados = new List<Empleado>();
        private List<Animal> _animales = new List<Animal>();
        private List<Potrero> _potreros = new List<Potrero>();
        private List<Vacuna> _vacunas = new List<Vacuna>();

        #region Singleton

        private static Sistema s_instancia;

        public static Sistema Instancia
        {
            get
            {
                if (s_instancia == null) s_instancia = new Sistema();
                return s_instancia;
            }
        }
        private Sistema()
        {
            PrecargaPotreros();
            PrecargaVacunas();
            PrecargaAnimales();
            PrecargaAnimalVacuna();
            PrecargaAnimalEnPotrero();
            PrecargaEmpleados();
            PrecargaTareas();

        }
        #endregion
        public List<Empleado> Empleados
        {
            get { return _empleados; }
        }
        public List<Animal> Animales
        {
            get { return _animales; }
        }
        public List<Potrero> Potreros
        {
            get { return _potreros; }
        }
        public List<Vacuna> Vacunas
        {
            get { return _vacunas; }
        }

        #region Precargas
        private void PrecargaAnimales()
        {
            AltaAnimal(new Bovino("85800001", Sexo.Macho, "Wagyu", new DateTime(2022, 02, 15), 150.45, 605.45, 150, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800002", Sexo.Hembra, "Angus", new DateTime(2022, 11, 20), 130.67, 550.30, 140, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800003", Sexo.Macho, "Hereford", new DateTime(2022, 04, 02), 160.20, 620.75, 155, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800004", Sexo.Hembra, "Limousin", new DateTime(2021, 09, 10), 145.80, 590.20, 148, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800005", Sexo.Macho, "Charolais", new DateTime(2022, 01, 08), 155.30, 615.90, 152, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800006", Sexo.Hembra, "Holstein", new DateTime(2021, 12, 05), 135.90, 560.40, 142, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800007", Sexo.Macho, "Brahman", new DateTime(2022, 03, 18), 170.10, 630.80, 160, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800008", Sexo.Hembra, "Simmental", new DateTime(2022, 10, 25), 140.50, 575.20, 145, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800009", Sexo.Macho, "Angus", new DateTime(2022, 02, 28), 152.70, 610.10, 151, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800010", Sexo.Hembra, "Hereford", new DateTime(2021, 08, 14), 128.40, 540.80, 138, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800011", Sexo.Macho, "Charolais", new DateTime(2022, 03, 05), 158.20, 625.30, 154, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800012", Sexo.Hembra, "Limousin", new DateTime(2022, 11, 30), 133.80, 555.60, 141, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800013", Sexo.Macho, "Simmental", new DateTime(2021, 01, 15), 162.80, 618.90, 158, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800014", Sexo.Hembra, "Wagyu", new DateTime(2022, 09, 22), 137.20, 565.40, 143, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800015", Sexo.Macho, "Brahman", new DateTime(2021, 04, 10), 175.60, 635.50, 163, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800016", Sexo.Hembra, "Holstein", new DateTime(2022, 10, 08), 145.30, 585.70, 147, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800017", Sexo.Macho, "Angus", new DateTime(2021, 02, 20), 155.90, 612.80, 153, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800018", Sexo.Hembra, "Hereford", new DateTime(2021, 08, 25), 130.80, 545.20, 139, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800019", Sexo.Macho, "Charolais", new DateTime(2022, 03, 12), 160.40, 620.20, 156, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800020", Sexo.Hembra, "Limousin", new DateTime(2021, 12, 02), 135.60, 555.80, 142, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800021", Sexo.Macho, "Simmental", new DateTime(2020, 01, 20), 165.20, 625.90, 159, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800022", Sexo.Hembra, "Wagyu", new DateTime(2022, 09, 28), 140.10, 570.60, 144, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800023", Sexo.Macho, "Brahman", new DateTime(2021, 04, 15), 180.20, 640.30, 165, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800024", Sexo.Hembra, "Holstein", new DateTime(2022, 10, 15), 150.20, 590.10, 148, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800025", Sexo.Macho, "Angus", new DateTime(2020, 03, 01), 158.30, 618.40, 155, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800026", Sexo.Hembra, "Hereford", new DateTime(2022, 09, 05), 132.70, 550.90, 140, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800027", Sexo.Macho, "Charolais", new DateTime(2021, 03, 18), 162.10, 622.50, 157, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800028", Sexo.Hembra, "Limousin", new DateTime(2022, 12, 12), 137.90, 560.30, 143, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800029", Sexo.Macho, "Simmental", new DateTime(2021, 01, 25), 168.40, 630.10, 161, true, false, TipoAlimento.Grano));
            AltaAnimal(new Bovino("85800030", Sexo.Hembra, "Wagyu", new DateTime(2022, 10, 01), 142.80, 575.60, 145, false, false, TipoAlimento.Pastura));
            AltaAnimal(new Bovino("85800031", Sexo.Hembra, "Wagyu", new DateTime(2021, 10, 01), 142.80, 575.60, 145, false, false, TipoAlimento.Pastura));

            AltaAnimal(new Ovino("95800001", Sexo.Macho, "Dorper", new DateTime(2021, 10, 27), 15.35, 75, 50, false, false, 10));
            AltaAnimal(new Ovino("95800002", Sexo.Hembra, "Merino", new DateTime(2021, 8, 14), 12.75, 65, 45, true, false, 8));
            AltaAnimal(new Ovino("95800003", Sexo.Macho, "Suffolk", new DateTime(2021, 9, 5), 14.20, 70, 48, false, false, 9));
            AltaAnimal(new Ovino("95800004", Sexo.Hembra, "Rambouillet", new DateTime(2021, 7, 22), 13.80, 68, 47, true, false, 7));
            AltaAnimal(new Ovino("95800005", Sexo.Macho, "Cotswold", new DateTime(2021, 11, 9), 16.10, 80, 55, false, false, 11));
            AltaAnimal(new Ovino("95800006", Sexo.Hembra, "Lincoln", new DateTime(2021, 6, 30), 11.90, 62, 42, true, false, 10));
            AltaAnimal(new Ovino("95800007", Sexo.Macho, "Leicester", new DateTime(2021, 12, 18), 17.25, 85, 58, false, false, 12));
            AltaAnimal(new Ovino("95800008", Sexo.Hembra, "Cheviot", new DateTime(2021, 5, 17), 10.60, 55, 38, true, false, 9));
            AltaAnimal(new Ovino("95800009", Sexo.Macho, "Romney", new DateTime(2021, 10, 3), 15.90, 78, 53, false, false, 13));
            AltaAnimal(new Ovino("95800010", Sexo.Hembra, "Jacob", new DateTime(2021, 9, 21), 14.50, 72, 49, true, false, 11));
            AltaAnimal(new Ovino("95800011", Sexo.Macho, "Dorset", new DateTime(2021, 7, 8), 13.40, 66, 45, false, false, 10));
            AltaAnimal(new Ovino("95800012", Sexo.Hembra, "Targhee", new DateTime(2021, 11, 28), 16.80, 82, 56, true, false, 8));
            AltaAnimal(new Ovino("95800013", Sexo.Macho, "Merino", new DateTime(2021, 6, 15), 11.40, 60, 41, false, false, 9));
            AltaAnimal(new Ovino("95800014", Sexo.Hembra, "Dorper", new DateTime(2021, 12, 5), 17.00, 84, 57, true, false, 10));
            AltaAnimal(new Ovino("95800015", Sexo.Macho, "Rambouillet", new DateTime(2021, 8, 24), 12.20, 64, 44, false, false, 11));
            AltaAnimal(new Ovino("95800016", Sexo.Hembra, "Suffolk", new DateTime(2021, 10, 11), 15.10, 76, 52, true, false, 9));
            AltaAnimal(new Ovino("95800017", Sexo.Macho, "Lincoln", new DateTime(2021, 5, 30), 13.70, 67, 46, false, false, 8));
            AltaAnimal(new Ovino("95800018", Sexo.Hembra, "Leicester", new DateTime(2021, 11, 18), 16.50, 81, 55, true, false, 12));
            AltaAnimal(new Ovino("95800019", Sexo.Macho, "Cotswold", new DateTime(2021, 6, 7), 11.10, 58, 40, false, false, 10));
            AltaAnimal(new Ovino("95800020", Sexo.Hembra, "Cheviot", new DateTime(2021, 12, 27), 18.20, 88, 60, true, false, 7));
            AltaAnimal(new Ovino("95800021", Sexo.Macho, "Jacob", new DateTime(2021, 9, 14), 14.80, 74, 51, false, false, 11));
            AltaAnimal(new Ovino("95800022", Sexo.Hembra, "Dorset", new DateTime(2021, 7, 1), 12.90, 63, 43, true, false, 9));
            AltaAnimal(new Ovino("95800023", Sexo.Macho, "Targhee", new DateTime(2021, 11, 20), 16.20, 79, 54, false, false, 13));
            AltaAnimal(new Ovino("95800024", Sexo.Hembra, "Merino", new DateTime(2021, 6, 9), 10.80, 56, 39, true, false, 10));
            AltaAnimal(new Ovino("95800025", Sexo.Macho, "Dorper", new DateTime(2021, 12, 30), 18.00, 87, 59, false, false, 12));
            AltaAnimal(new Ovino("95800026", Sexo.Hembra, "Rambouillet", new DateTime(2021, 8, 16), 12.40, 65, 45, true, false, 11));
            AltaAnimal(new Ovino("95800027", Sexo.Macho, "Suffolk", new DateTime(2021, 10, 3), 15.50, 77, 53, false, false, 10));
            AltaAnimal(new Ovino("95800028", Sexo.Hembra, "Lincoln", new DateTime(2021, 7, 20), 13.20, 66, 45, true, false, 9));
            AltaAnimal(new Ovino("95800029", Sexo.Macho, "Leicester", new DateTime(2021, 11, 8), 16.70, 82, 56, false, false, 12));
            AltaAnimal(new Ovino("95800030", Sexo.Hembra, "Cheviot", new DateTime(2021, 5, 25), 11.50, 60, 41, true, false, 8));

        }

        private void PrecargaEmpleados()
        {
            AltaEmpleado(new Capataz(5, "diegoro39@hotmail.com", "fulanito123", "Diego", new DateTime(2019, 09, 09)));
            AltaEmpleado(new Capataz(5, "nicolasgomez3@gmail.com", "pepito123", "Nicolas", new DateTime(2019, 10, 11)));
            AltaEmpleado(new Peon("peon1@example.com", "aBc123!!", "Juan", new DateTime(2023, 04, 15), true));
            AltaEmpleado(new Peon("peon2@example.com", "XyZ456##", "María", new DateTime(2023, 07, 21), false));
            AltaEmpleado(new Peon("peon3@example.com", "789AbC@@", "Carlos", new DateTime(2023, 10, 05), true));
            AltaEmpleado(new Peon("peon4@example.com", "123CdE!!", "Laura", new DateTime(2023, 02, 11), false));
            AltaEmpleado(new Peon("peon5@example.com", "456DeF##", "Ana", new DateTime(2023, 09, 18), true));
            AltaEmpleado(new Peon("peon6@example.com", "GhI789@@", "Pedro", new DateTime(2023, 06, 30), false));
            AltaEmpleado(new Peon("peon7@example.com", "12JkLm##", "Sofía", new DateTime(2023, 11, 09), true));
            AltaEmpleado(new Peon("peon8@example.com", "345MnO@@", "Daniel", new DateTime(2023, 03, 25), false));
            AltaEmpleado(new Peon("peon9@example.com", "678PqR!!", "Paula", new DateTime(2023, 08, 14), true));
            AltaEmpleado(new Peon("peon10@example.com", "901StU##", "Martín", new DateTime(2023, 05, 07), false));
        }

        //Metodo para poder completar la precarga de AnialVacuna, el cual me retorna un objeto AniamlVacuna
        public AnimalVacuna PrecargaParaPrecargaAnimalVacuna(string nombreVacuna, DateTime fechaVac)
        {
            Vacuna v1 = ObtenerVacunaPorNombre(nombreVacuna);
            AnimalVacuna vacAn = new AnimalVacuna(v1, fechaVac);
            return vacAn;
        }
        private void PrecargaAnimalVacuna()
        {
            AgregarVacunaAAnimal("85800001", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2024, 05, 09)));
            AgregarVacunaAAnimal("85800002", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2024, 2, 20)));
            AgregarVacunaAAnimal("85800003", PrecargaParaPrecargaAnimalVacuna("Clostridial", new DateTime(2024, 4, 2)));
            AgregarVacunaAAnimal("85800004", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2024, 05, 10)));
            AgregarVacunaAAnimal("85800005", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2024, 4, 8)));
            AgregarVacunaAAnimal("85800006", PrecargaParaPrecargaAnimalVacuna("Rabia", new DateTime(2024, 02, 5)));
            AgregarVacunaAAnimal("85800007", PrecargaParaPrecargaAnimalVacuna("Neumonía", new DateTime(2024, 3, 18)));
            AgregarVacunaAAnimal("85800008", PrecargaParaPrecargaAnimalVacuna("Anaplasmosis", new DateTime(2024, 1, 25)));
            AgregarVacunaAAnimal("85800010", PrecargaParaPrecargaAnimalVacuna("Peste Porcina", new DateTime(2024, 1, 14)));
            AgregarVacunaAAnimal("85800011", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2024, 4, 5)));
            AgregarVacunaAAnimal("85800012", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2023, 12, 30)));
            AgregarVacunaAAnimal("85800014", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2023, 12, 22)));
            AgregarVacunaAAnimal("85800015", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2024, 4, 10)));
            AgregarVacunaAAnimal("85800017", PrecargaParaPrecargaAnimalVacuna("Neumonía", new DateTime(2024, 4, 20)));
            AgregarVacunaAAnimal("85800018", PrecargaParaPrecargaAnimalVacuna("Anaplasmosis", new DateTime(2023, 11, 25)));
            AgregarVacunaAAnimal("85800019", PrecargaParaPrecargaAnimalVacuna("Pasteurelosis", new DateTime(2024, 3, 12)));
            AgregarVacunaAAnimal("85800020", PrecargaParaPrecargaAnimalVacuna("Peste Porcina", new DateTime(2024, 3, 2)));
            AgregarVacunaAAnimal("85800021", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2024, 4, 20)));
            AgregarVacunaAAnimal("85800022", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2024, 02, 28)));
            AgregarVacunaAAnimal("85800023", PrecargaParaPrecargaAnimalVacuna("Clostridial", new DateTime(2024, 4, 15)));
            AgregarVacunaAAnimal("85800024", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2023, 12, 15)));
            AgregarVacunaAAnimal("85800025", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2024, 3, 1)));
            AgregarVacunaAAnimal("85800026", PrecargaParaPrecargaAnimalVacuna("Rabia", new DateTime(2023, 12, 5)));
            AgregarVacunaAAnimal("85800027", PrecargaParaPrecargaAnimalVacuna("Neumonía", new DateTime(2024, 3, 18)));
            AgregarVacunaAAnimal("85800028", PrecargaParaPrecargaAnimalVacuna("Anaplasmosis", new DateTime(2023, 12, 12)));
            AgregarVacunaAAnimal("85800029", PrecargaParaPrecargaAnimalVacuna("Pasteurelosis", new DateTime(2024, 3, 25)));
            AgregarVacunaAAnimal("85800030", PrecargaParaPrecargaAnimalVacuna("Peste Porcina", new DateTime(2023, 12, 1)));
            AgregarVacunaAAnimal("95800001", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2024, 1, 27)));
            AgregarVacunaAAnimal("95800002", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2023, 12, 14)));
            AgregarVacunaAAnimal("95800003", PrecargaParaPrecargaAnimalVacuna("Clostridial", new DateTime(2023, 12, 5)));
            AgregarVacunaAAnimal("95800004", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2023, 12, 22)));
            AgregarVacunaAAnimal("95800005", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2024, 3, 9)));
            AgregarVacunaAAnimal("95800006", PrecargaParaPrecargaAnimalVacuna("Rabia", new DateTime(2023, 12, 30)));
            AgregarVacunaAAnimal("95800007", PrecargaParaPrecargaAnimalVacuna("Neumonía", new DateTime(2024, 3, 18)));
            AgregarVacunaAAnimal("95800008", PrecargaParaPrecargaAnimalVacuna("Anaplasmosis", new DateTime(2024, 4, 17)));
            AgregarVacunaAAnimal("95800009", PrecargaParaPrecargaAnimalVacuna("Pasteurelosis", new DateTime(2023, 12, 3)));
            AgregarVacunaAAnimal("95800010", PrecargaParaPrecargaAnimalVacuna("Peste Porcina", new DateTime(2023, 12, 21)));
            AgregarVacunaAAnimal("95800011", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2023, 12, 8)));
            AgregarVacunaAAnimal("95800012", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2024, 2, 28)));
            AgregarVacunaAAnimal("95800013", PrecargaParaPrecargaAnimalVacuna("Clostridial", new DateTime(2023, 9, 15)));
            AgregarVacunaAAnimal("95800014", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2024, 2, 5)));
            AgregarVacunaAAnimal("95800015", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2023, 11, 24)));
            AgregarVacunaAAnimal("95800016", PrecargaParaPrecargaAnimalVacuna("Rabia", new DateTime(2023, 12, 11)));
            AgregarVacunaAAnimal("95800017", PrecargaParaPrecargaAnimalVacuna("Neumonía", new DateTime(2023, 12, 3)));
            AgregarVacunaAAnimal("95800018", PrecargaParaPrecargaAnimalVacuna("Anaplasmosis", new DateTime(2024, 2, 18)));
            AgregarVacunaAAnimal("95800019", PrecargaParaPrecargaAnimalVacuna("Pasteurelosis", new DateTime(2023, 12, 7)));
            AgregarVacunaAAnimal("95800020", PrecargaParaPrecargaAnimalVacuna("Peste Porcina", new DateTime(2023, 12, 27)));
            AgregarVacunaAAnimal("95800021", PrecargaParaPrecargaAnimalVacuna("Aftosa", new DateTime(2024, 5, 14)));
            AgregarVacunaAAnimal("95800022", PrecargaParaPrecargaAnimalVacuna("Carbunco", new DateTime(2023, 12, 1)));
            AgregarVacunaAAnimal("95800023", PrecargaParaPrecargaAnimalVacuna("Clostridial", new DateTime(2023, 11, 20)));
            AgregarVacunaAAnimal("95800024", PrecargaParaPrecargaAnimalVacuna("Leptospirosis", new DateTime(2023, 12, 9)));
            AgregarVacunaAAnimal("95800025", PrecargaParaPrecargaAnimalVacuna("Brucelosis", new DateTime(2023, 12, 30)));

        }
        private void PrecargaPotreros()
        {
            AltaPotrero(new Potrero("Potrero sector b1", 25, 20));
            AltaPotrero(new Potrero("Potrero sector b2", 300, 240));
            AltaPotrero(new Potrero("Potrero sector b3", 180, 240));
            AltaPotrero(new Potrero("Potrero sector b4", 350, 290));
            AltaPotrero(new Potrero("Potrero sector b5", 220, 180));
            AltaPotrero(new Potrero("Potrero sector b6", 270, 210));
            AltaPotrero(new Potrero("Potrero sector b7", 400, 320));
            AltaPotrero(new Potrero("Potrero sector b8", 210, 170));
            AltaPotrero(new Potrero("Potrero sector b9", 320, 260));
            AltaPotrero(new Potrero("Potrero sector b10", 290, 230));
        }
        private void PrecargaAnimalEnPotrero()
        {
            AgregarAnimalAPotrero("85800001", 1);
            AgregarAnimalAPotrero("85800002", 1);
            AgregarAnimalAPotrero("85800003", 1);
            AgregarAnimalAPotrero("85800004", 1);
            AgregarAnimalAPotrero("85800005", 1);
            AgregarAnimalAPotrero("85800006", 1);
            AgregarAnimalAPotrero("85800007", 1);
            AgregarAnimalAPotrero("85800008", 1);
            AgregarAnimalAPotrero("85800009", 1);
            AgregarAnimalAPotrero("85800010", 1);
            AgregarAnimalAPotrero("85800011", 1);
            AgregarAnimalAPotrero("85800012", 1);
            AgregarAnimalAPotrero("85800013", 1);
            AgregarAnimalAPotrero("85800014", 1);
            AgregarAnimalAPotrero("85800015", 1);
            AgregarAnimalAPotrero("85800016", 1);
            AgregarAnimalAPotrero("85800017", 9);
            AgregarAnimalAPotrero("85800018", 10);
            AgregarAnimalAPotrero("85800019", 8);
            AgregarAnimalAPotrero("85800020", 7);
            AgregarAnimalAPotrero("85800021", 8);
            AgregarAnimalAPotrero("85800022", 2);
            AgregarAnimalAPotrero("85800023", 3);
            AgregarAnimalAPotrero("85800024", 4);
            AgregarAnimalAPotrero("85800025", 5);
            AgregarAnimalAPotrero("85800026", 6);
            AgregarAnimalAPotrero("85800027", 7);
            AgregarAnimalAPotrero("85800028", 8);
            AgregarAnimalAPotrero("85800029", 9);
            AgregarAnimalAPotrero("85800030", 10);

            AgregarAnimalAPotrero("95800001", 10);
            AgregarAnimalAPotrero("95800002", 1);
            AgregarAnimalAPotrero("95800003", 2);
            AgregarAnimalAPotrero("95800004", 3);
            AgregarAnimalAPotrero("95800005", 4);
            AgregarAnimalAPotrero("95800006", 5);
            AgregarAnimalAPotrero("95800007", 6);
            AgregarAnimalAPotrero("95800008", 7);
            AgregarAnimalAPotrero("95800009", 8);
            AgregarAnimalAPotrero("95800010", 9);
            AgregarAnimalAPotrero("95800011", 10);
            AgregarAnimalAPotrero("95800012", 5);
            AgregarAnimalAPotrero("95800013", 4);
            AgregarAnimalAPotrero("95800014", 6);
            AgregarAnimalAPotrero("95800015", 7);
            AgregarAnimalAPotrero("95800016", 4);
            AgregarAnimalAPotrero("95800017", 9);
            AgregarAnimalAPotrero("95800018", 3);
            AgregarAnimalAPotrero("95800019", 1);
            AgregarAnimalAPotrero("95800020", 7);
            AgregarAnimalAPotrero("95800021", 6);
            AgregarAnimalAPotrero("95800022", 4);
            AgregarAnimalAPotrero("95800023", 9);
            AgregarAnimalAPotrero("95800024", 7);
            AgregarAnimalAPotrero("95800025", 10);
            AgregarAnimalAPotrero("95800026", 10);
            AgregarAnimalAPotrero("95800027", 8);
            AgregarAnimalAPotrero("95800028", 8);
            AgregarAnimalAPotrero("95800029", 9);
            AgregarAnimalAPotrero("95800030", 7);
        }
        public void PrecargaTareas()
        {
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 27), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 24), true, new DateTime(2024, 04, 25), "No hubo problema")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 23), true, new DateTime(2024, 04, 23), "Completado")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 26), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 17), true, new DateTime(2024, 04, 17), "Todo bien")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 18), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 11), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 13), true, new DateTime(2024, 04, 15), "Completado")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 14), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 16), "No hubo problema")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 16), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 09), true, new DateTime(2024, 04, 09), "Todo bien")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 07), false, new DateTime(), "")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 05), true, new DateTime(2024, 04, 06), "Ya se hizo")));
            AgregarTareaAPeon("peon1@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 03), true, new DateTime(2024, 04, 03), "No hubo problema")));

            AgregarTareaAPeon("peon2@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 28), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 27), true, new DateTime(2024, 04, 28), "No hubo problema")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 14), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 15), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 13), true, new DateTime(2024, 04, 13), "Ya se hizo")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 25), true, new DateTime(2024, 04, 25), "Todo bien")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 11), true, new DateTime(2024, 04, 12), "Todo bien")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 16), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 18), true, new DateTime(2024, 04, 18), "Completado")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 12), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 08), true, new DateTime(2024, 04, 09), "Todo bien")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 07), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 04), true, new DateTime(2024, 04, 05), "No hubo problema")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 02), false, new DateTime(), "")));
            AgregarTareaAPeon("peon2@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 22), false, new DateTime(), "")));

            AgregarTareaAPeon("peon3@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 16), "No hubo problema")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 29), true, new DateTime(2024, 04, 30), "Completado")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 28), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 27), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 26), true, new DateTime(2024, 04, 27), "Todo bien")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 25), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 24), true, new DateTime(2024, 04, 25), "No hubo problema")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 23), true, new DateTime(2024, 04, 24), "Completado")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 22), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 21), true, new DateTime(2024, 04, 22), "Todo bien")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 20), true, new DateTime(2024, 04, 20), "Ya se hizo")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 19), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 18), true, new DateTime(2024, 04, 19), "Completado")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 17), false, new DateTime(), "")));
            AgregarTareaAPeon("peon3@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 16), true, new DateTime(2024, 04, 17), "Todo bien")));

            AgregarTareaAPeon("peon4@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 25), true, new DateTime(2024, 04, 27), "No hubo problema")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 02), true, new DateTime(2024, 04, 03), "No hubo problema")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 04), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 05), true, new DateTime(2024, 04, 06), "Todo bien")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 07), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 08), true, new DateTime(2024, 04, 09), "No hubo problema")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 10), true, new DateTime(2024, 04, 11), "Completado")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 11), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 12), true, new DateTime(2024, 04, 13), "Todo bien")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 15), "No hubo problema")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 16), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 18), true, new DateTime(2024, 04, 18), "Ya se hizo")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 20), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 22), false, new DateTime(), "")));
            AgregarTareaAPeon("peon4@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 24), true, new DateTime(2024, 04, 24), "Completado")));

            AgregarTareaAPeon("peon5@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 02), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 20), true, new DateTime(2024, 04, 20), "Todo bien")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 22), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 23), true, new DateTime(2024, 04, 24), "No hubo problema")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 19), true, new DateTime(2024, 04, 21), "Todo bien")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 18), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 16), "No hubo problema")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 28), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 29), true, new DateTime(2024, 04, 29), "Todo bien")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 25), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 26), true, new DateTime(2024, 04, 27), "Ya se hizo")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 30), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 08), true, new DateTime(2024, 04, 08), "Completado")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 06), false, new DateTime(), "")));
            AgregarTareaAPeon("peon5@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 05), true, new DateTime(2024, 04, 07), "Todo bien")));

            AgregarTareaAPeon("peon6@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 09), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 01), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 02), true, new DateTime(2024, 04, 02), "No hubo problema")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 03), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 04), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 05), true, new DateTime(2024, 04, 06), "Ya se hizo")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 06), true, new DateTime(2024, 04, 08), "Todo bien")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 07), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 08), true, new DateTime(2024, 04, 11), "No hubo problema")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 10), true, new DateTime(2024, 04, 14), "Todo bien")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 11), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 12), true, new DateTime(2024, 04, 17), "Completado")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 13), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 14), false, new DateTime(), "")));
            AgregarTareaAPeon("peon6@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 21), "No hubo problema")));

            AgregarTareaAPeon("peon7@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 30), true, new DateTime(2024, 04, 30), "Todo bien")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 29), true, new DateTime(2024, 04, 29), "No hubo problema")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 28), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 27), true, new DateTime(2024, 04, 27), "Completado")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 26), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 25), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 24), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 23), true, new DateTime(2024, 04, 23), "Todo bien")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 22), true, new DateTime(2024, 04, 22), "No hubo problema")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 21), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 20), true, new DateTime(2024, 04, 20), "Ya se hizo")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 19), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 18), true, new DateTime(2024, 04, 18), "Todo bien")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 17), false, new DateTime(), "")));
            AgregarTareaAPeon("peon7@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 16), true, new DateTime(2024, 04, 16), "No hubo problema")));

            AgregarTareaAPeon("peon8@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 03), true, new DateTime(2024, 04, 04), "Completado")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 05), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 07), true, new DateTime(2024, 04, 08), "No hubo problema")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 09), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 11), true, new DateTime(2024, 04, 12), "Todo bien")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 13), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 16), "Ya se hizo")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 17), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 19), true, new DateTime(2024, 04, 20), "Todo bien")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 21), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 23), true, new DateTime(2024, 04, 24), "No hubo problema")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 25), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 27), false, new DateTime(), "")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 29), true, new DateTime(2024, 04, 30), "Completado")));
            AgregarTareaAPeon("peon8@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 01), false, new DateTime(), "")));

            AgregarTareaAPeon("peon9@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 15), true, new DateTime(2024, 04, 15), "Todo bien")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 14), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 16), true, new DateTime(2024, 04, 17), "Ya se hizo")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 20), true, new DateTime(2024, 04, 22), "Todo bien")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 21), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 19), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 02), true, new DateTime(2024, 04, 05), "No hubo problema")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 04), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 03), true, new DateTime(2024, 04, 07), "Completado")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 09), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 07), true, new DateTime(2024, 04, 12), "No hubo problema")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 08), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 13), true, new DateTime(2024, 04, 19), "Todo bien")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 12), false, new DateTime(), "")));
            AgregarTareaAPeon("peon9@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 14), true, new DateTime(2024, 04, 21), "Ya se hizo")));

            AgregarTareaAPeon("peon10@example.com", (new Tarea("Alimentar bovinos", new DateTime(2024, 04, 20), true, new DateTime(2024, 04, 21), "Completado")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Cargar y descargar materiales", new DateTime(2024, 04, 19), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Limpiar y mantener los espacios", new DateTime(2024, 04, 18), true, new DateTime(2024, 04, 18), "Todo bien")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Preparar terreno para la siembra", new DateTime(2024, 04, 17), true, new DateTime(2024, 04, 18), "No hubo problema")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Cosechar cultivos", new DateTime(2024, 04, 16), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Cavar zanjas", new DateTime(2024, 04, 15), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Instalar cercas y vallas", new DateTime(2024, 04, 21), true, new DateTime(2024, 04, 21), "Completado")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Pintar superficies", new DateTime(2024, 04, 22), true, new DateTime(2024, 04, 23), "Ya se hizo")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Cortar el césped", new DateTime(2024, 04, 23), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Mantenimiento de equipos", new DateTime(2024, 04, 24), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Realizar reparaciones menores", new DateTime(2024, 04, 25), true, new DateTime(2024, 04, 27), "Todo bien")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Embalaje y empaquetado de productos", new DateTime(2024, 04, 05), false, new DateTime(), "")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Instalar sistema de riego", new DateTime(2024, 04, 06), true, new DateTime(2024, 04, 06), "No hubo problema")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Organizar los almacenes y depósitos", new DateTime(2024, 04, 07), true, new DateTime(2024, 04, 08), "Todo bien")));
            AgregarTareaAPeon("peon10@example.com", (new Tarea("Nivelar terreno con tractor", new DateTime(2024, 04, 08), false, new DateTime(), "")));

        }
        public void PrecargaVacunas()
        {
            AgregarVacunas(new Vacuna("Aftosa", "Para prevenir la fiebre aftosa", "aftovirus de la familia Picornaviridae"));
            AgregarVacunas(new Vacuna("Carbunco", "Para prevenir el carbunco", "Bacillus anthracis"));
            AgregarVacunas(new Vacuna("Clostridial", "Para prevenir enfermedades causadas por Clostridium", "Clostridium spp."));
            AgregarVacunas(new Vacuna("Leptospirosis", "Para prevenir la leptospirosis", "Leptospira spp."));
            AgregarVacunas(new Vacuna("Brucelosis", "Para prevenir la brucelosis", "Brucella spp."));
            AgregarVacunas(new Vacuna("Rabia", "Para prevenir la rabia", "virus de la rabia"));
            AgregarVacunas(new Vacuna("Neumonía", "Para prevenir la neumonía", "virus y bacterias"));
            AgregarVacunas(new Vacuna("Anaplasmosis", "Para prevenir la anaplasmosis", "Anaplasma spp."));
            AgregarVacunas(new Vacuna("Pasteurelosis", "Para prevenir la pasteurelosis", "Pasteurella spp."));
            AgregarVacunas(new Vacuna("Peste Porcina", "Para prevenir la peste porcina", "virus de la peste porcina"));
        }
        #endregion

        //Agrego las vacunas a la lista de vacunas para poder agregarle al animal
        public void AgregarVacunas(Vacuna unaVac)
        {
            if (unaVac == null) throw new Exception("La vacuna no puede ser nula");
            unaVac.Validar();
            _vacunas.Add(unaVac);
        }

        //Agrega un objeto vacuna nuevo
        public void AgregarVacuna(Vacuna va)
        {
            if (va == null) throw new Exception("La vacuna que quiere agregar es nula");
            va.Validar();
            _vacunas.Add(va);
        }
        //Metodo para poder agregar una vacuna a un animal desde consola
        public void AgregarVacunaAAnimal(string caravana, AnimalVacuna unaVac)
        {
            Animal unA = ObtenerAnimalPorCaravana(caravana);
            if (unA.FechaNacimiento.AddMonths(3) > unaVac.FechaVacunacion) throw new Exception("El animal aun no tiene 3 meses de nacido");
            if (unA == null) throw new Exception("No se encontro esa caravana entre los animales");
            unA.AgregarVacuna(unaVac);

        }
        public void AgregarAnimalAPotrero(string caravana, int id)
        {
            Potrero potrero = ObtenerPotreroPorId(id);
            if (potrero == null) throw new Exception("No existe potrero con ese Id");
            Animal animal = ObtenerAnimalPorCaravana(caravana);
            if (animal == null) throw new Exception("No existe la caravana dada");
            potrero.AgregarAnimalListaPotrero(animal);
        }

        public List<Potrero> MostrarPotrerosPorCantYHect(int cantHecPotrero, int cantAnimalesPotrero)
        {
            List<Potrero> listado = new List<Potrero>();
            foreach (Potrero potrero in _potreros)
            {
                if (cantHecPotrero < potrero.Hectareas && cantAnimalesPotrero < potrero.CantidadAnimales)
                {
                    listado.Add(potrero);
                }
            }
            listado.Sort();
            return listado;
        }

        public void AgregarTareaAPeon(string email, Tarea ta)
        {
            Peon p = ObtenerPeonPorEmail(email);
            if (p == null) throw new Exception("No existe el mail dado");
            if (p.FechaDeIngreso > ta.FechaTarea) throw new Exception($"En la fecha indicada no se encontraba {p.Nombre} dado de alta");
            p.AgregarTarea(ta);
        }

        // Metodo par que el peon finalice su tarea.
        public void FinalizarTareaPeon(string email, int id, string comentario, DateTime fechaFin)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(comentario) || id < 0) throw new Exception("Revisar los datos cargados");
            Peon p = ObtenerPeonPorEmail(email);
            if (p == null) throw new Exception("No se encontro el peon");
            p.FinTarea(id, comentario, fechaFin);
        }
        public Potrero ObtenerPotreroPorId(int idPotrero)
        {
            Potrero potreroBuscado = null;
            int i = 0;
            while (i < _potreros.Count && potreroBuscado == null)
            {
                if (_potreros[i].Identificador == idPotrero) potreroBuscado = _potreros[i];
                i++;


            }
            return potreroBuscado;
        }

        //Busca por email    
        public Peon ObtenerPeonPorEmail(string email)
        {
            Peon peonBuscado = null;
            int i = 0;
            while (i < _empleados.Count && peonBuscado == null)
            {
                if (_empleados[i] is Peon && _empleados[i].Email == email)
                {
                    peonBuscado = (Peon)_empleados[i]; //Castear o convertir un empleado en peon
                }
                i++;
            }
            return peonBuscado;
        }
        //Busco por caravana la fecha de nacimiento del animal
        public DateTime ObtenerFechaNacPorCaravana(string caravana)
        {
            Animal caravanaBuscada = ObtenerAnimalPorCaravana(caravana);
            if (caravanaBuscada != null)
            {
                return caravanaBuscada.FechaNacimiento;
            }
            throw new Exception($"No se encontró un animal con la caravana '{caravana}'");
        }
        //Busco animal por caravana
        public Animal ObtenerAnimalPorCaravana(string caravana)
        {
            Animal caravanaBuscada = null;

            int i = 0;
            while (i < _animales.Count && caravanaBuscada == null)
            {
                if (_animales[i].Caravana.ToUpper() == caravana.ToUpper()) caravanaBuscada = _animales[i];
                i++;
            }
            return caravanaBuscada;
        }
        public List<Animal> AnimalesPorTipoYPeso(string tipo, int peso)
        {
            List<Animal> listado = new List<Animal>();
            foreach (Animal a in _animales)
            {
                if (tipo == a.Tipo())
                {
                    if (a.PesoKGAnimal > peso)
                    {
                        listado.Add(a);
                    }
                }
            }
            return listado;
        }

        //Busco la vacuna por nombre
        public Vacuna ObtenerVacunaPorNombre(string nombre)
        {
            Vacuna buscado = null;
            int i = 0;
            while (i < _vacunas.Count && buscado == null)
            {
                if (_vacunas[i].Nombre.ToUpper() == nombre.ToUpper()) buscado = _vacunas[i];
                i++;
            }
            return buscado;
        }
        public void AltaAnimal(Animal animal)
        {
            animal.Validar();
            if (_animales.Contains(animal)) throw new Exception("Ya existe un animal con esa caravana");
            _animales.Add(animal);
        }
        public void AltaEmpleado(Empleado empleado)
        {
            if (empleado == null) throw new Exception("El empleado no puede ser nulo");
            empleado.Validar();
            if (_empleados.Contains(empleado)) throw new Exception("Ya existe usuario registrado con ese email");           
            _empleados.Add(empleado);
        }
        public void AltaPotrero(Potrero potrero)
        {
            if (potrero == null) throw new Exception("El potrero no puede ser nulo");
            potrero.Validar();           
            _potreros.Add(potrero);
        }
        public List<Empleado> ListaPeones()
        {
            List<Empleado> listado = new List<Empleado>();
            foreach (Empleado e in _empleados)
            {
                if (e is Peon)
                {
                    listado.Add(e);
                }
            }
            return listado;
        }
        public List<Tarea> ListaTareaDePeonPorEmail(string email)
        {
            List<Tarea> listado = new List<Tarea>();
            Peon p = ObtenerPeonPorEmail(email);
            foreach (Tarea t in p.Tareas)
            {
                listado.Add(t);
            }
            return listado;
        }
        public List<Animal> ListaAnimalesLibre()
        {
            List<Animal> listado = new List<Animal>();
            foreach (Animal a in _animales)
            {
                if (!a.EstaEnPotrero) listado.Add(a);
            }
            return listado;
        }
        public List<Tarea> ListadoTareasPendientesPorEmail(string email)
        {
            Peon p = ObtenerPeonPorEmail(email);
            List<Tarea> listado = p.ListaTareasPendientes();
            listado.Sort();
            return listado;
        }

        public Empleado Login(string email, string password)
        {
            Empleado empleado = null;
            int i = 0;
            while (empleado == null && i < _empleados.Count)
            {
                if (_empleados[i].Email == email && _empleados[i].Contrasenia == password) empleado = _empleados[i];
                i++;
            }
            return empleado;
        }
    }
}

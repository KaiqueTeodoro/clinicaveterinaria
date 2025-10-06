using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinicaVeterinaria
{
    class controlMenu
    {
        //declarar a variável que representará as classes control
        private ControlAnimal controleAnimal;
        private ControlRaca controleRaca;
        private ControlTutor controleTutor;

        public controlMenu()
        {
            controleAnimal = new ControlAnimal();
            controleRaca = new ControlRaca();
            controleTutor = new ControlTutor();
        }

    }
}

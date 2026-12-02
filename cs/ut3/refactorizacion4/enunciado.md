Mejorar la legibilidad y encapsulación de la clase Personaje utilizando las herramientas de refactorización de Visual Studio Code, sin modificar su comportamiento ni el resultado que muestra al ejecutarse.


1- Propiedades autoimplementadas (Ctrl + .): Coloca el cursor encima de cada propiedad (Nombre, Clase, PuntosVida, Experiencia, Nivel), pulsa Ctrl + . y selecciona Use auto property para eliminar los cinco atributos privados con guion bajo y reducir cada propiedad a una sola línea.

2- Actualización de referencias internas: Sustituye dentro de los métodos RecibirDanio, Curar, GanarExperiencia y ObtenerEstado el acceso directo a los atributos privados (_nombre, _clase, _puntosVida, _experiencia, _nivel) por sus propiedades correspondientes (Nombre, Clase, PuntosVida, Experiencia, Nivel).

3. Encapsulamiento de escritura (private set): Añade el modificador private delante de set en las propiedades PuntosVida, Experiencia y Nivel para impedir que puedan modificarse directamente desde fuera de la clase (solo deben cambiar mediante RecibirDanio, Curar o GanarExperiencia).
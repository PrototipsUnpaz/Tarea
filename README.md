 
 Single Responsibility Principle (Responsabilidad Única):

hice que cada clase solo se centre en la accion principal:

(MoviPlayer) se centra solo en el movimiento del personaje 
(DisparoPlayer) se centra en disparar el arma que estes usando 
(Armas) es una interfaz con un metodo llamado disparo
(Arco) es una abstraccion de Armas y utiliza su metodo Disparo 
(Pistola) es una abstraccion de Armas y utiliza su metodo Disparo 
(ElegirArma) Se encarga de elegir que arma va a usar el jugador 

Dependency Inversion Principle (Inversión de Dependencias):

hice que el jugador no dependa de las clases arco o pistola sino que dependa de la interfaz Armas 

 

Algoritmo Act2_Lecc15_inciso2
	Definir billete, contador100, suma100, i como Entero
	Escribir "===CLASIFICACION DE BILLETES==="
	contador100 = 0 
	suma100 = 0 
		Para i = 1 Hasta 10 Hacer
			Escribir "Ingrese la denominación del billete ", i
			Leer billete
			Si billete == 100 Entonces
				contador100 = contador100 + 1
				suma100 = suma100 + 100
			Fin Si
		Fin Para
			
	Escribir "Cantidad de billetes de $100 encontrados: ", contador100
	Escribir "Dinero total en billetes de $100: $", suma100
FinAlgoritmo

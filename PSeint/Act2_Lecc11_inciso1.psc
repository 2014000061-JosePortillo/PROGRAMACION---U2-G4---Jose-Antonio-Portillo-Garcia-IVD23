Algoritmo Act2_Lecc11_inciso1
	Definir num, i Como Entero
	Definir result como Real
	Escribir "==FACTORIALES DE UN NUMERO==="
	Escribir "Ingrese un número:"
	result = 1
    Leer num
	Para i=1 Hasta num Con Paso 1 Hacer
		result = result * i
	Fin Para
	Escribir "El factorial de ", num, " es: ", result
FinAlgoritmo

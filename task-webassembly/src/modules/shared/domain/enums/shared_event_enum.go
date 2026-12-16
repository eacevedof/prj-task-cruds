package enums

var SharedEventEnum = struct {
	LANGUAGE_CHANGE_REQUESTED string
	LANGUAGE_CHANGED          string
	BACKEND_CHANGE_REQUESTED  string
	API_REQUEST_STARTED       string
	API_REQUEST_FINISHED      string
}{
	LANGUAGE_CHANGE_REQUESTED: "shared.language-change-requested",
	// el idioma ya cambio: las vistas repintan lo que generan por go (tablas, selects)
	LANGUAGE_CHANGED: "shared.language-changed",
	// {backendCode}: el usuario elige otro back (php, go, rust, nodejs, java, python, csharp); la pagina se recarga contra el
	BACKEND_CHANGE_REQUESTED: "shared.backend-change-requested",
	// una llamada a la API empieza/termina (con exito o no): el modal de progreso se abre/cierra;
	// FINISHED lleva {operationName, durationMs, isOk} para el footer de tiempos de respuesta
	API_REQUEST_STARTED:  "shared.api-request-started",
	API_REQUEST_FINISHED: "shared.api-request-finished",
}

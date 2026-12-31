# LM Dev

Proyecto de prueba donde trabajan los agentes de la Plataforma agéntica. Sirve para comprobar, con cambios pequeños y datos ficticios, que una historia aprobada termina en un PR probado y revisable.

La plataforma (orquestador, skills, controles y Sala de agentes) vive en otro repositorio, `plataforma-agentica`. Están separados para que un agente no pueda modificar las reglas que lo controlan.

## Cómo avanza una historia

1. Ángel aprueba la historia.
2. El Planificador presenta un plan y espera aprobación en la Sala.
3. El Programador lo construye en un contenedor aislado.
4. Pruebas, Seguridad y Revisor validan el cambio por separado.
5. Ángel decide. Si acepta, el cambio llega aquí como PR.

Si se rechaza, vuelve al plan o al código según corresponda. Si hay ambigüedad o faltan permisos, el agente se detiene y pregunta.

## Estado

- HU-01 y HU-02 están integradas: crear, consultar y completar una tarea. Las hicieron los agentes.
- La plataforma abre el PR al aprobar. GitHub compila, prueba y busca secretos y paquetes con fallas conocidas.

## Archivos

- [`AGENTS.md`](AGENTS.md): reglas para cualquier agente.
- [`HU-01.md`](HU-01.md): primera historia.
- [`docs/historial/plan-inicial.md`](docs/historial/plan-inicial.md): plan anterior, solo como referencia.

El seguimiento se lleva en la app [Plataforma agéntica](https://claude.ai/artifact/KMUVuAfm4kYGfKj1hp7LNp). Es la única fuente de avance.

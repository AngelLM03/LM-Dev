# LM Dev

Proyecto de prueba donde trabajan los agentes de la Plataforma agéntica. Sirve para comprobar, con cambios pequeños y datos ficticios, que una historia aprobada termina en un PR probado y revisable.

La plataforma (orquestador, skills, controles y Sala de agentes) vive en otro repositorio, `plataforma-agentica`. Están separados para que un agente no pueda modificar las reglas que lo controlan.

## Cómo avanza una historia

1. Ángel aprueba la historia.
2. El agente presenta un plan y espera aprobación.
3. El agente trabaja en una rama y abre un PR en borrador con su evidencia.
4. Las pruebas y una revisión independiente validan el cambio.
5. Ángel decide si se integra.

Si se rechaza, vuelve al plan o al código según corresponda. Si hay ambigüedad o faltan permisos, el agente se detiene y pregunta.

## Estado

- HU-01 espera la aprobación de Ángel. Todavía no hay código.
- El ciclo se inicia a mano. No hay automatización ni CI configurados.

## Archivos

- [`AGENTS.md`](AGENTS.md): reglas para cualquier agente.
- [`HU-01.md`](HU-01.md): primera historia.
- [`docs/historial/plan-inicial.md`](docs/historial/plan-inicial.md): plan anterior, solo como referencia.

El seguimiento se lleva en la app [Plataforma agéntica](https://claude.ai/artifact/KMUVuAfm4kYGfKj1hp7LNp). Es la única fuente de avance.

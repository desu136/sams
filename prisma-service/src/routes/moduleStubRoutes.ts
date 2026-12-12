import { Router } from 'express';

/**
 * Creates a clean placeholder router for module owners to register their
 * domain-specific Prisma data-access endpoints without modifying shared index files.
 */
export function createModuleStubRouter(moduleName: string): Router {
  const router = Router();

  router.get('/status', (_req, res) => {
    res.status(200).json({
      success: true,
      message: `${moduleName} internal data routes are ready for implementation.`,
      data: { module: moduleName },
    });
  });

  return router;
}


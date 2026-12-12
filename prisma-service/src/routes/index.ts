import { Router } from 'express';
import healthRoutes from './healthRoutes';
import { createModuleStubRouter } from './moduleStubRoutes';
import roleRoutes from './roleRoutes';
import userRoutes from './userRoutes';

const internalRouter = Router();

internalRouter.use('/health', healthRoutes);
internalRouter.use('/roles', roleRoutes);
internalRouter.use('/users', userRoutes);
internalRouter.use('/academic', createModuleStubRouter('academic'));
internalRouter.use('/students', createModuleStubRouter('students'));
internalRouter.use('/courses', createModuleStubRouter('courses'));
internalRouter.use('/attendance', createModuleStubRouter('attendance'));

export default internalRouter;


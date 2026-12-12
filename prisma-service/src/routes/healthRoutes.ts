import { Router } from 'express';
import { internalHealthCheck } from '../controllers/healthController';

const router = Router();

router.get('/', internalHealthCheck);

export default router;


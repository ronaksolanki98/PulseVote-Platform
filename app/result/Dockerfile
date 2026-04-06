FROM node:20-bullseye-slim AS base

ENV NODE_ENV=production
WORKDIR /usr/src/app

COPY package*.json ./
RUN npm install --production

COPY public ./public
COPY src ./src

FROM base AS dev
ENV NODE_ENV=development
CMD ["node", "--watch", "src/server.js"]

FROM base AS final
EXPOSE 80
CMD ["node", "src/server.js"]

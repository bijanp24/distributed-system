# Placeholder web container. Replace with multi-stage Angular build later:
#   FROM node:20-alpine AS build
#   WORKDIR /app
#   COPY package*.json ./
#   RUN npm ci
#   COPY . .
#   RUN npm run build
#   FROM nginx:alpine
#   COPY --from=build /app/dist /usr/share/nginx/html
FROM nginx:alpine
COPY index.html /usr/share/nginx/html/index.html
EXPOSE 80

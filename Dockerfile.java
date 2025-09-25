# Dockerfile.java - build & run do app Java
FROM openjdk:17-slim AS build
WORKDIR /app
COPY FileProcessor.java ./
COPY data.txt ./
RUN javac FileProcessor.java

FROM openjdk:17-slim
WORKDIR /app
COPY --from=build /app/FileProcessor.class ./
COPY --from=build /app/data.txt ./
CMD ["java", "FileProcessor"]

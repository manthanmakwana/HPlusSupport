##Rebuild docker after making any changes to the project
docker build -t hplussport.api:local .

##Remove image from the docker
docker rm -f hplussport-api-container

##Add new image to the docker
docker run -d --name hplussport-api-container --network hplus-network -p 5000:8080 -e ASPNETCORE_ENVIRONMENT=Development -e "ConnectionStrings__Shop=Server=hplus-mysql;Port=3306;Database=HPlusSport;User=hplus_app;Password=admin123" hplussport.api:local

##MySQL container
docker build -t hplussport.api:local .
docker rm -f hplussport-api-container
docker run -d --name hplussport-api-container --network hplus-network -p 5000:8080 -e ASPNETCORE_ENVIRONMENT=Development -e "ConnectionStrings__Shop=Server=hplus-mysql;Port=3306;Database=HPlusSport;User=hplus_app;admin123" hplussport.api:local


